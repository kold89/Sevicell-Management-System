using System.Windows;
using System.Windows.Media;

namespace WpfApp1.Views;

public partial class ConfirmDialog : Window
{
    // Sin confirmText el diálogo solo informa (botón Cerrar)
    public ConfirmDialog(string title, string message, string? confirmText = null,
                         Brush? color = null, string cancelText = "Cancelar")
    {
        InitializeComponent();
        txtTitle.Text = title;
        txtMessage.Text = message;
        btnCancel.Content = cancelText;

        if (confirmText is null)
            btnConfirm.Visibility = Visibility.Collapsed;

        btnConfirm.Content = confirmText;
        btnConfirm.Background = color;
        Loaded += (_, _) => btnCancel.Focus();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
