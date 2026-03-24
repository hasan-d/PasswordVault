using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PasswordVault.Services;

namespace PasswordVault.Views
{
    public partial class ChangePasswordDialog : Window
    {
        private readonly VaultService _vaultService;

        public ChangePasswordDialog(VaultService vaultService)
        {
            InitializeComponent();
            _vaultService = vaultService;
        }

        private void txtNewPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordStrength(txtNewPassword.Password);
        }

        private void UpdatePasswordStrength(string password)
        {
            int strength = PasswordGeneratorService.CalculateStrength(password);
            passwordStrengthBar.Value = strength;

            var (color, label) = strength switch
            {
                0 => ("#dc3545", "Very Weak"),
                1 => ("#dc3545", "Weak"),
                2 => ("#ffc107", "Fair"),
                3 => ("#17a2b8", "Good"),
                4 => ("#28a745", "Strong"),
                5 => ("#28a745", "Very Strong"),
                _ => ("#888", "")
            };

            passwordStrengthBar.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color));
            txtPasswordStrength.Text = label;
            txtPasswordStrength.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color));
        }

        private void btnChange_Click(object sender, RoutedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Password))
            {
                txtError.Text = "Please enter your current password.";
                txtError.Visibility = Visibility.Visible;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Password))
            {
                txtError.Text = "Please enter a new password.";
                txtError.Visibility = Visibility.Visible;
                return;
            }

            if (txtNewPassword.Password.Length < 8)
            {
                txtError.Text = "New password must be at least 8 characters.";
                txtError.Visibility = Visibility.Visible;
                return;
            }

            if (txtNewPassword.Password != txtConfirmPassword.Password)
            {
                txtError.Text = "New passwords do not match.";
                txtError.Visibility = Visibility.Visible;
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to change your master password?",
                "Confirm Change",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            var error = _vaultService.ChangeMasterPassword(txtCurrentPassword.Password, txtNewPassword.Password);

            if (error != null)
            {
                txtError.Text = error;
                txtError.Visibility = Visibility.Visible;
                return;
            }

            MessageBox.Show(
                "Master password changed successfully!",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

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
