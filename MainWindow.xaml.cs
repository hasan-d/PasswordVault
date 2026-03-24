using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
using PasswordVault.Models;
using PasswordVault.Services;
using PasswordVault.Views;

namespace PasswordVault
{
    public partial class MainWindow : Window
    {
        private readonly VaultService _vaultService;
        private readonly PasswordGeneratorService _passwordGenerator;
        private PasswordEntry? _selectedEntry;
        private bool _isPasswordVisible = false;
        private DispatcherTimer? _autoLockTimer;
        private DateTime _lastActivity;
        private int _autoLockMinutes = 5;

        public MainWindow()
        {
            InitializeComponent();
            _vaultService = new VaultService();
            _passwordGenerator = new PasswordGeneratorService();

            if (_vaultService.VaultExists)
            {
                CreateVaultPanel.Visibility = Visibility.Collapsed;
                UnlockPanel.Visibility = Visibility.Visible;
            }
            else
            {
                CreateVaultPanel.Visibility = Visibility.Visible;
                UnlockPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void StartAutoLockTimer()
        {
            _lastActivity = DateTime.Now;
            _autoLockTimer?.Stop();
            _autoLockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            _autoLockTimer.Tick += AutoLockTimer_Tick;
            _autoLockTimer.Start();
        }

        private void StopAutoLockTimer()
        {
            _autoLockTimer?.Stop();
            _autoLockTimer = null;
        }

        private void ResetAutoLockTimer()
        {
            if (_autoLockMinutes > 0)
            {
                _lastActivity = DateTime.Now;
            }
        }

        private void AutoLockTimer_Tick(object? sender, EventArgs e)
        {
            if (_autoLockMinutes > 0)
            {
                var elapsed = DateTime.Now - _lastActivity;
                if (elapsed.TotalMinutes >= _autoLockMinutes)
                {
                    LockVault();
                    ShowToast("Vault locked due to inactivity", "#dc3545");
                }
            }
        }

        private void TrackActivity(object sender, MouseEventArgs e)
        {
            ResetAutoLockTimer();
        }

        private void ShowToast(string message, string color = "#28a745")
        {
            txtToast.Text = message;
            ToastNotification.Background = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
            ToastNotification.Visibility = Visibility.Visible;

            Task.Delay(3000).ContinueWith(_ =>
            {
                Dispatcher.Invoke(() => ToastNotification.Visibility = Visibility.Collapsed);
            });
        }

        private void btnCreateVault_Click(object sender, RoutedEventArgs e)
        {
            var password = txtNewPassword.Password;
            var confirm = txtConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                txtLoginStatus.Text = "Password cannot be empty";
                return;
            }

            if (password.Length < 8)
            {
                txtLoginStatus.Text = "Password must be at least 8 characters";
                return;
            }

            if (password != confirm)
            {
                txtLoginStatus.Text = "Passwords do not match";
                return;
            }

            try
            {
                _vaultService.CreateVault(password);
                ShowVault();
                txtStatus.Text = "Vault created successfully!";
                ShowToast("Vault created successfully!");
            }
            catch (Exception ex)
            {
                txtLoginStatus.Text = $"Error: {ex.Message}";
            }
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            var password = txtMasterPassword.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                txtLoginStatus.Text = "Enter your password";
                return;
            }

            if (_vaultService.UnlockVault(password))
            {
                ShowVault();
                txtStatus.Text = "Vault unlocked";
                ShowToast("Welcome back!");
            }
            else
            {
                txtLoginStatus.Text = "Invalid password";
            }
        }

        private void ShowVault()
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            VaultPanel.Visibility = Visibility.Visible;
            LoadEntries();
            StartAutoLockTimer();
            MouseMove += TrackActivity;
            KeyDown += (s, e) => ResetAutoLockTimer();
        }

        private void LockVault()
        {
            StopAutoLockTimer();
            MouseMove -= TrackActivity;
            _vaultService.LockVault();
            VaultPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            txtMasterPassword.Password = string.Empty;
            txtNewPassword.Password = string.Empty;
            txtConfirmPassword.Password = string.Empty;
            txtLoginStatus.Text = string.Empty;
            txtSearch.Text = string.Empty;
            _selectedEntry = null;
        }

        private void LoadEntries()
        {
            lstEntries.ItemsSource = _vaultService.GetAllEntries();
            EmptyState.Visibility = Visibility.Visible;
            EntryDetails.Visibility = Visibility.Collapsed;
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            LockVault();
            ShowToast("Vault locked", "#ffc107");
        }

        private void cboAutoLock_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboAutoLock.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                _autoLockMinutes = int.Parse(item.Tag.ToString()!);
                ResetAutoLockTimer();
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Password Vault Backup|*.pvbak",
                DefaultExt = "pvbak",
                FileName = $"vault_backup_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == true)
            {
                var exportPasswordDialog = new ExportPasswordDialog();
                exportPasswordDialog.Owner = this;

                if (exportPasswordDialog.ShowDialog() == true)
                {
                    var exportPassword = exportPasswordDialog.ExportPassword;
                    var confirmPassword = exportPasswordDialog.ConfirmPassword;

                    if (exportPassword != confirmPassword)
                    {
                        ShowToast("Passwords do not match", "#dc3545");
                        return;
                    }

                    try
                    {
                        _vaultService.ExportVault(dialog.FileName, exportPassword);
                        ShowToast("Vault exported successfully!");
                        txtStatus.Text = "Export successful";
                    }
                    catch (Exception ex)
                    {
                        ShowToast($"Export failed: {ex.Message}", "#dc3545");
                    }
                }
            }
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Password Vault Backup|*.pvbak|All Files|*.*",
                DefaultExt = "pvbak"
            };

            if (dialog.ShowDialog() == true)
            {
                var importDialog = new ImportDialog();
                importDialog.Owner = this;

                if (importDialog.ShowDialog() == true)
                {
                    var masterPassword = importDialog.MasterPassword;
                    var exportPassword = importDialog.ExportPassword;

                    var result = _vaultService.ImportVault(dialog.FileName, masterPassword, exportPassword);

                    if (result == null)
                    {
                        LoadEntries();
                        ShowToast("Entries imported successfully!");
                        txtStatus.Text = "Import successful";
                    }
                    else
                    {
                        ShowToast(result, "#dc3545");
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ResetAutoLockTimer();
            var query = txtSearch.Text;
            if (string.IsNullOrWhiteSpace(query))
            {
                LoadEntries();
            }
            else
            {
                lstEntries.ItemsSource = _vaultService.SearchEntries(query);
            }
        }

        private void lstEntries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ResetAutoLockTimer();
            _selectedEntry = lstEntries.SelectedItem as PasswordEntry;
            if (_selectedEntry != null)
            {
                ShowEntryDetails(_selectedEntry);
            }
        }

        private void ShowEntryDetails(PasswordEntry entry)
        {
            EmptyState.Visibility = Visibility.Collapsed;
            EntryDetails.Visibility = Visibility.Visible;

            txtEntryTitle.Text = entry.Title;
            txtEntryUsername.Text = entry.Username;
            txtEntryPassword.Text = "••••••••";
            txtEntryUrl.Text = string.IsNullOrWhiteSpace(entry.Url) ? "No URL" : entry.Url;
            txtEntryCategory.Text = entry.Category;
            txtEntryNotes.Text = string.IsNullOrWhiteSpace(entry.Notes) ? "No notes" : entry.Notes;

            _isPasswordVisible = false;
            btnShowPassword.Content = "Show";
        }

        private void btnAddEntry_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            var entry = new PasswordEntry { Title = "New Entry" };
            var window = new EntryWindow(entry, _vaultService, true);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _vaultService.AddEntry(entry);
                LoadEntries();
                txtStatus.Text = "Entry added";
                ShowToast("Entry added!");
            }
        }

        private void btnEditEntry_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null) return;

            var entry = _selectedEntry.Clone();
            var window = new EntryWindow(entry, _vaultService, false);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _vaultService.UpdateEntry(entry);
                LoadEntries();
                txtStatus.Text = "Entry updated";
                ShowToast("Entry updated!");
            }
        }

        private void btnDeleteEntry_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null) return;

            var result = MessageBox.Show(
                $"Delete '{_selectedEntry.Title}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _vaultService.DeleteEntry(_selectedEntry.Id);
                LoadEntries();
                txtStatus.Text = "Entry deleted";
                ShowToast("Entry deleted!", "#ffc107");
            }
        }

        private void btnCopyUsername_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null) return;
            Clipboard.SetText(_selectedEntry.Username);
            txtStatus.Text = "Username copied!";
            ShowToast("Username copied to clipboard");
        }

        private void btnCopyPassword_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null) return;

            var password = _vaultService.DecryptPassword(_selectedEntry.EncryptedPassword);
            Clipboard.SetText(password);
            txtStatus.Text = "Password copied! (clears in 30s)";
            ShowToast("Password copied (clears in 30s)");

            Task.Run(async () =>
            {
                await Task.Delay(30000);
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (Clipboard.GetText() == password)
                    {
                        Clipboard.Clear();
                    }
                });
            });
        }

        private void btnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null) return;

            if (_isPasswordVisible)
            {
                txtEntryPassword.Text = "••••••••";
                btnShowPassword.Content = "Show";
                _isPasswordVisible = false;
            }
            else
            {
                var password = _vaultService.DecryptPassword(_selectedEntry.EncryptedPassword);
                txtEntryPassword.Text = password;
                btnShowPassword.Content = "Hide";
                _isPasswordVisible = true;

                Task.Run(async () =>
                {
                    await Task.Delay(10000);
                    Dispatcher.Invoke(() =>
                    {
                        if (_isPasswordVisible)
                        {
                            txtEntryPassword.Text = "••••••••";
                            btnShowPassword.Content = "Show";
                            _isPasswordVisible = false;
                        }
                    });
                });
            }
        }

        private void txtEntryUrl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ResetAutoLockTimer();
            if (_selectedEntry == null || string.IsNullOrWhiteSpace(_selectedEntry.Url)) return;

            try
            {
                var url = _selectedEntry.Url;
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                    url = "https://" + url;

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch
            {
                txtStatus.Text = "Could not open URL";
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            var window = new PasswordGeneratorWindow(_passwordGenerator);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                Clipboard.SetText(window.GeneratedPassword);
                txtStatus.Text = "Password generated and copied!";
                ShowToast("Password generated!");
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            ResetAutoLockTimer();
            var window = new ChangePasswordDialog(_vaultService);
            window.Owner = this;
            window.ShowDialog();
        }
    }
}
