using System;
using System.Security.Cryptography;
using System.Text;

namespace PasswordVault.Services
{
    public class PasswordGeneratorService
    {
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Numbers = "0123456789";
        private const string Symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        public string Generate(int length, bool useUppercase, bool useNumbers, bool useSymbols)
        {
            var charset = Lowercase;
            if (useUppercase) charset += Uppercase;
            if (useNumbers) charset += Numbers;
            if (useSymbols) charset += Symbols;

            if (string.IsNullOrEmpty(charset))
                charset = Lowercase;

            var result = new StringBuilder(length);
            using var rng = RandomNumberGenerator.Create();

            var bytes = new byte[length];
            rng.GetBytes(bytes);

            for (int i = 0; i < length; i++)
            {
                result.Append(charset[bytes[i] % charset.Length]);
            }

            return result.ToString();
        }

        public static int CalculateStrength(string password)
        {
            if (string.IsNullOrEmpty(password)) return 0;

            int score = 0;

            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;
            if (password.Length >= 16) score++;

            if (password.Any(char.IsLower)) score++;
            if (password.Any(char.IsUpper)) score++;
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(c => Symbols.Contains(c))) score++;

            return Math.Min(score, 5);
        }

        public static string GetStrengthLabel(int strength)
        {
            return strength switch
            {
                0 => "None",
                1 => "Weak",
                2 => "Fair",
                3 => "Good",
                4 => "Strong",
                5 => "Very Strong",
                _ => "Unknown"
            };
        }
    }
}
