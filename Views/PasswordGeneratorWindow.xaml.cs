using System.Windows;
using System.Windows.Controls;
using PasswordVault.Services;

namespace PasswordVault.Views
{
    public partial class PasswordGeneratorWindow : Window
    {
        private readonly PasswordGeneratorService _generator;

        public string GeneratedPassword { get; private set; } = string.Empty;

        public PasswordGeneratorWindow(PasswordGeneratorService generator)
        {
            InitializeComponent();
            _generator = generator;

            sliderLength.ValueChanged += (s, e) =>
            {
                txtLength.Text = ((int)sliderLength.Value).ToString();
                GeneratePassword();
            };

            chkUppercase.Checked += (s, e) => GeneratePassword();
            chkUppercase.Unchecked += (s, e) => GeneratePassword();
            chkNumbers.Checked += (s, e) => GeneratePassword();
            chkNumbers.Unchecked += (s, e) => GeneratePassword();
            chkSymbols.Checked += (s, e) => GeneratePassword();
            chkSymbols.Unchecked += (s, e) => GeneratePassword();

            GeneratePassword();
        }

        private void GeneratePassword()
        {
            int length = (int)sliderLength.Value;
            bool useUppercase = chkUppercase.IsChecked == true;
            bool useNumbers = chkNumbers.IsChecked == true;
            bool useSymbols = chkSymbols.IsChecked == true;

            GeneratedPassword = _generator.Generate(length, useUppercase, useNumbers, useSymbols);
            txtGeneratedPassword.Text = GeneratedPassword;
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            GeneratePassword();
        }

        private void btnUse_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
