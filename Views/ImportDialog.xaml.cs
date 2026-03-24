using System.Windows;

namespace PasswordVault.Views
{
    public partial class ImportDialog : Window
    {
        public string MasterPassword { get; private set; } = string.Empty;
        public string ExportPassword { get; private set; } = string.Empty;

        public ImportDialog()
        {
            InitializeComponent();
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMasterPassword.Password))
            {
                MessageBox.Show("Please enter your master password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MasterPassword = txtMasterPassword.Password;
            ExportPassword = txtExportPassword.Password;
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
