using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Views;

public partial class DialogAddRepair : Window
{
    public DialogAddRepair()
    {
        InitializeComponent();
        Loaded += (_, _) => txtCustomerName.Focus();
    }

    private void OnlyDigits(object sender, TextCompositionEventArgs e) =>
        e.Handled = !e.Text.All(char.IsAsciiDigit);

    private static bool Check(bool valid, TextBlock error, string message)
    {
        error.Text = valid ? "" : message;
        return valid;
    }

    // Se usa & (no &&) para mostrar todos los errores a la vez
    private bool ValidateFields(string phone, string imei) =>
        Check(!string.IsNullOrWhiteSpace(txtCustomerName.Text), errCustomerName,
              "Escribe el nombre del cliente") &
        Check(phone.Length == 8 && phone.All(char.IsAsciiDigit), errPhone,
              "El teléfono debe tener 8 dígitos") &
        Check(!string.IsNullOrWhiteSpace(txtDeviceName.Text), errDeviceName,
              "Escribe la marca y el modelo") &
        Check(imei.Length == 0 || (imei.Length == 15 && imei.All(char.IsAsciiDigit)), errImei,
              "El IMEI debe tener 15 dígitos") &
        Check(!string.IsNullOrWhiteSpace(txtProblem.Text), errProblem,
              "Describe el problema");

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        string phone = txtPhone.Text.Trim();
        string imei = txtImei.Text.Trim();

        if (!ValidateFields(phone, imei))
            return;

        btnSave.IsEnabled = false; // evita guardar dos veces
        try
        {
            await using var db = new SevicellDbContext();

            db.RepairDrafts.Add(new RepairDraft
            {
                CustomerName = txtCustomerName.Text.Trim(),
                Phone = phone, 
                DeviceName = txtDeviceName.Text.Trim(),
                Imei = imei,
                Problem = txtProblem.Text.Trim(),
                StatusId = 1,
                StatusName = "Ingresado",
                CreatedAt = DateTime.Now
            });

            await db.SaveChangesAsync();
            DialogResult = true;
        }
        catch (Exception exception)
        {
            ToastService.ShowError($"No fue posible guardar el ingreso: {exception.Message}");
            btnSave.IsEnabled = true;
        }
    }
}
