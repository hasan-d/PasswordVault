using System.Windows;

namespace PasswordVault.Views
{
    public partial class ExportPasswordDialog : Window
    {
        public string ExportPassword { get; private set; } = string.Empty;
        public string ConfirmPassword { get; private set; } = string.Empty;

        public ExportPasswordDialog()
        {
            InitializeComponent();
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtExportPassword.Password))
            {
                MessageBox.Show("Please enter a password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (txtExportPassword.Password != txtConfirmPassword.Password)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ExportPassword = txtExportPassword.Password;
            ConfirmPassword = txtConfirmPassword.Password;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
