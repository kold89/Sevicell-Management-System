using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Views;

public partial class RepairListPage : Page
{
    private sealed record StatusOption(int Id, string Name);

    private readonly List<RepairDraft> _allRepairs = new();
    private readonly DispatcherTimer _toastTimer = new() { Interval = TimeSpan.FromSeconds(3) };
    private bool _isChangingStatus;

    public RepairListPage()
    {
        InitializeComponent();
        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            toast.Visibility = Visibility.Collapsed;
        };
        Loaded += async (_, _) => await LoadRepairsAsync();
    }

    private async Task LoadRepairsAsync()
    {
        try
        {
            await LoadStatusesAsync();

            await using var db = new SevicellDbContext();
            var repairs = await db.RepairDrafts
                .AsNoTracking()
                .OrderByDescending(repair => repair.Id)
                .ToListAsync();

            _allRepairs.Clear();
            _allRepairs.AddRange(repairs);
            ApplyFilter();
        }
        catch (Exception exception)
        {
            ToastService.ShowError($"No fue posible cargar las reparaciones: {exception.Message}");
        }
    }

    // Se cargan una sola vez para no perder el filtro elegido
    private async Task LoadStatusesAsync()
    {
        if (cmbEstado.ItemsSource is not null)
            return;

        await using var db = new SevicellDbContext();
        var statuses = await db.OrderStatuses
            .AsNoTracking()
            .OrderBy(status => status.Id)
            .Select(status => new StatusOption(status.Id, status.Name))
            .ToListAsync();

        statuses.Insert(0, new StatusOption(0, "Todos"));
        cmbEstado.ItemsSource = statuses;
        cmbEstado.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        string text = txtBuscar.Text.Trim();
        int statusId = cmbEstado.SelectedValue as int? ?? 0;

        bool Matches(string? value) =>
            value?.Contains(text, StringComparison.CurrentCultureIgnoreCase) == true;

        var result = _allRepairs
            .Where(r => statusId == 0 || r.StatusId == statusId)
            .Where(r => text.Length == 0 ||
                Matches(r.Id.ToString()) || Matches(r.CustomerName) ||
                Matches(r.DeviceName) || Matches(r.Imei) || Matches(r.Problem))
            .ToList();

        dgOrders.ItemsSource = result;
        txtEmpty.Visibility = result.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded) ApplyFilter();
    }

    private void cmbEstado_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) ApplyFilter();
    }

    private void BtnGoBack_Click(object sender, RoutedEventArgs e)
    {
        if (NavigationService?.CanGoBack == true)
            NavigationService.GoBack();
    }

    private async void BtnNuevoIngreso_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new DialogAddRepair { Owner = Window.GetWindow(this) };

        if (dialog.ShowDialog() == true)
            await LoadRepairsAsync();
    }

    private static string Describe(RepairDraft r) =>
        $"Folio {r.Id}\nCliente: {r.CustomerName}\nEquipo: {r.DeviceName}\nProblema: {r.Problem}";

    private bool ShowDialogDimmed(ConfirmDialog dialog)
    {
        dialog.Owner = Window.GetWindow(this);
        RootGrid.Opacity = 0.5;
        try
        {
            return dialog.ShowDialog() == true;
        }
        finally
        {
            RootGrid.Opacity = 1;
        }
    }

    private void BtnSee_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: RepairDraft repair })
            return;

        ShowDialogDimmed(new ConfirmDialog(
            $"Detalle del folio {repair.Id}",
            $"{Describe(repair)}\nIMEI: {repair.Imei}\nEstado: {repair.StatusName}",
            cancelText: "Cerrar"));
    }

    private async void BtnNext_Click(object sender, RoutedEventArgs e)
    {
        if (_isChangingStatus ||
            sender is not FrameworkElement { DataContext: RepairDraft repair })
            return;

        // Únicas transiciones válidas: 1 -> 2 -> 3
        (int newId, string newName, Brush color) = repair.StatusId switch
        {
            1 => (2, "Reparado", (Brush)new SolidColorBrush(Color.FromRgb(0x15, 0x65, 0xC0))),
            2 => (3, "Entregado", new SolidColorBrush(Color.FromRgb(0xA8, 0x4F, 0x00))),
            _ => (0, "", Brushes.Gray)
        };
        if (newId == 0)
            return;

        int expectedId = repair.StatusId;
        string lower = newName.ToLower();
        string message = Describe(repair);
        if (newId == 3)
            message += "\n\nVerifica que el cliente haya recibido el equipo.";

        if (!ShowDialogDimmed(new ConfirmDialog(
                $"¿Marcar como {lower}?", message, $"Sí, marcar {lower}", color)))
            return;

        _isChangingStatus = true;
        try
        {
            await using var db = new SevicellDbContext();

            // Solo actualiza si sigue en el estado que se mostró en pantalla
            int rows = await db.RepairDrafts
                .Where(r => r.Id == repair.Id && r.StatusId == expectedId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(r => r.StatusId, newId)
                    .SetProperty(r => r.StatusName, newName));

            await LoadRepairsAsync();

            if (rows == 0)
                ToastService.ShowError("La reparación ya cambió de estado o no existe.");
            else
                ShowSuccess($"Folio {repair.Id} marcado como {lower}");
        }
        catch (Exception exception)
        {
            ToastService.ShowError($"No fue posible actualizar el estado: {exception.Message}");
        }
        finally
        {
            _isChangingStatus = false;
        }
    }

    private void ShowSuccess(string message)
    {
        txtToast.Text = message;
        toast.Visibility = Visibility.Visible;
        _toastTimer.Stop();
        _toastTimer.Start();
    }
}
