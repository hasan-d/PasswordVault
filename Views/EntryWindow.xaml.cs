using System.Windows;
using System.Windows.Controls;
using PasswordVault.Models;
using PasswordVault.Services;

namespace PasswordVault.Views
{
    public partial class EntryWindow : Window
    {
        private readonly PasswordEntry _entry;
        private readonly VaultService _vaultService;
        private readonly bool _isNew;
        private bool _isPasswordVisible = false;

        public EntryWindow(PasswordEntry entry, VaultService vaultService, bool isNew)
        {
            InitializeComponent();
            _entry = entry;
            _vaultService = vaultService;
            _isNew = isNew;

            TitleText.Text = isNew ? "New Entry" : "Edit Entry";
            LoadData();
        }

        private void LoadData()
        {
            txtTitle.Text = _entry.Title;
            txtUsername.Text = _entry.Username;
            txtUrl.Text = _entry.Url;
            txtNotes.Text = _entry.Notes;

            if (!string.IsNullOrEmpty(_entry.EncryptedPassword))
            {
                var decrypted = _vaultService.DecryptPassword(_entry.EncryptedPassword);
                txtPassword.Password = decrypted;
            }

            for (int i = 0; i < cboCategory.Items.Count; i++)
            {
                if (cboCategory.Items[i] is ComboBoxItem item && item.Content.ToString() == _entry.Category)
                {
                    cboCategory.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnTogglePassword_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            if (_isPasswordVisible)
            {
                txtPasswordText.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtPasswordText.Visibility = Visibility.Visible;
                btnTogglePassword.Content = "Hide";
            }
            else
            {
                txtPassword.Password = txtPasswordText.Text;
                txtPasswordText.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                btnTogglePassword.Content = "Show";
            }
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordStrength(txtPassword.Password);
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

            passwordStrengthBar.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
            txtPasswordStrength.Text = label;
            txtPasswordStrength.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _entry.Title = txtTitle.Text.Trim();
            _entry.Username = txtUsername.Text.Trim();
            _entry.Url = txtUrl.Text.Trim();
            _entry.Notes = txtNotes.Text.Trim();
            _entry.Category = (cboCategory.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "General";

            if (_isPasswordVisible)
            {
                _entry.EncryptedPassword = txtPasswordText.Text;
            }
            else
            {
                _entry.EncryptedPassword = txtPassword.Password;
            }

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
