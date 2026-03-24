using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using PasswordVault.Models;

namespace PasswordVault.Services
{
    public class VaultService
    {
        private const string VaultFileName = "vault.dat";
        private static readonly string VaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PasswordVault",
            VaultFileName);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private byte[]? _encryptionKey;
        private VaultData? _vaultData;

        public bool IsUnlocked => _encryptionKey != null;

        public bool VaultExists => File.Exists(VaultPath);

        public List<string> GetCategories()
        {
            if (_vaultData == null) return new List<string> { "General" };
            return _vaultData.Entries
                .Select(e => e.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public void CreateVault(string masterPassword)
        {
            var salt = EncryptionService.GenerateSalt();
            var hash = EncryptionService.HashPassword(masterPassword, salt);
            _encryptionKey = EncryptionService.DeriveKey(masterPassword, salt);

            _vaultData = new VaultData
            {
                Salt = salt,
                HashedMasterPassword = hash
            };

            SaveVault();
        }

        public bool UnlockVault(string masterPassword)
        {
            try
            {
                _vaultData = LoadVault();
                if (_vaultData == null) return false;

                if (_vaultData.LockedUntil.HasValue && DateTime.Now < _vaultData.LockedUntil)
                {
                    return false;
                }

                var hash = EncryptionService.HashPassword(masterPassword, _vaultData.Salt);
                if (hash != _vaultData.HashedMasterPassword)
                {
                    _vaultData.FailedAttempts++;
                    if (_vaultData.FailedAttempts >= 5)
                    {
                        _vaultData.LockedUntil = DateTime.Now.AddMinutes(5);
                    }
                    SaveVault();
                    return false;
                }

                _vaultData.FailedAttempts = 0;
                _vaultData.LockedUntil = null;
                _encryptionKey = EncryptionService.DeriveKey(masterPassword, _vaultData.Salt);
                SaveVault();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void LockVault()
        {
            _encryptionKey = null;
        }

        public List<PasswordEntry> GetAllEntries()
        {
            if (_vaultData == null || _encryptionKey == null)
                return new List<PasswordEntry>();

            return _vaultData.Entries.ToList();
        }

        public List<PasswordEntry> SearchEntries(string query)
        {
            if (_vaultData == null || _encryptionKey == null || string.IsNullOrWhiteSpace(query))
                return GetAllEntries();

            var lowerQuery = query.ToLowerInvariant();
            return _vaultData.Entries
                .Where(e => e.Title.ToLowerInvariant().Contains(lowerQuery) ||
                           e.Username.ToLowerInvariant().Contains(lowerQuery) ||
                           e.Url.ToLowerInvariant().Contains(lowerQuery) ||
                           e.Category.ToLowerInvariant().Contains(lowerQuery))
                .ToList();
        }

        public void AddEntry(PasswordEntry entry)
        {
            if (_vaultData == null || _encryptionKey == null) return;

            entry.EncryptedPassword = EncryptionService.Encrypt(entry.EncryptedPassword, _encryptionKey);
            entry.ModifiedAt = DateTime.Now;
            _vaultData.Entries.Add(entry);
            SaveVault();
        }

        public void UpdateEntry(PasswordEntry entry)
        {
            if (_vaultData == null || _encryptionKey == null) return;

            var existing = _vaultData.Entries.FirstOrDefault(e => e.Id == entry.Id);
            if (existing != null)
            {
                var index = _vaultData.Entries.IndexOf(existing);
                entry.EncryptedPassword = EncryptionService.Encrypt(entry.EncryptedPassword, _encryptionKey);
                entry.ModifiedAt = DateTime.Now;
                _vaultData.Entries[index] = entry;
                SaveVault();
            }
        }

        public void DeleteEntry(string id)
        {
            if (_vaultData == null) return;

            var entry = _vaultData.Entries.FirstOrDefault(e => e.Id == id);
            if (entry != null)
            {
                _vaultData.Entries.Remove(entry);
                SaveVault();
            }
        }

        public string DecryptPassword(string encryptedPassword)
        {
            if (_encryptionKey == null) return string.Empty;
            return EncryptionService.Decrypt(encryptedPassword, _encryptionKey);
        }

        public string? ChangeMasterPassword(string currentPassword, string newPassword)
        {
            try
            {
                if (_vaultData == null)
                    return "Vault not loaded";

                var currentHash = EncryptionService.HashPassword(currentPassword, _vaultData.Salt);
                if (currentHash != _vaultData.HashedMasterPassword)
                    return "Current password is incorrect";

                var oldKey = _encryptionKey;

                var newSalt = EncryptionService.GenerateSalt();
                var newHash = EncryptionService.HashPassword(newPassword, newSalt);
                var newKey = EncryptionService.DeriveKey(newPassword, newSalt);

                foreach (var entry in _vaultData.Entries)
                {
                    if (!string.IsNullOrEmpty(entry.EncryptedPassword))
                    {
                        var decrypted = EncryptionService.Decrypt(entry.EncryptedPassword, oldKey!);
                        if (!string.IsNullOrEmpty(decrypted))
                        {
                            entry.EncryptedPassword = EncryptionService.Encrypt(decrypted, newKey);
                        }
                    }
                }

                _vaultData.Salt = newSalt;
                _vaultData.HashedMasterPassword = newHash;
                _encryptionKey = newKey;

                SaveVault();
                return null;
            }
            catch (Exception ex)
            {
                return $"Error changing password: {ex.Message}";
            }
        }

        public void ExportVault(string filePath, string exportPassword)
        {
            if (_vaultData == null || _encryptionKey == null)
                throw new InvalidOperationException("Vault must be unlocked to export");

            var exportSalt = EncryptionService.GenerateSalt();
            var exportKey = EncryptionService.DeriveKey(exportPassword, exportSalt);

            var exportData = new VaultData
            {
                Salt = _vaultData.Salt,
                HashedMasterPassword = _vaultData.HashedMasterPassword,
                FailedAttempts = _vaultData.FailedAttempts,
                LockedUntil = _vaultData.LockedUntil
            };

            foreach (var entry in _vaultData.Entries)
            {
                exportData.Entries.Add(entry.Clone());
            }

            var json = JsonSerializer.Serialize(exportData, JsonOptions);
            var encrypted = EncryptionService.Encrypt(json, exportKey);

            var fileContent = new
            {
                Version = 1,
                Salt = exportSalt,
                Data = encrypted
            };

            var fileJson = JsonSerializer.Serialize(fileContent, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, fileJson);
        }

        public string? ImportVault(string filePath, string masterPassword, string? exportPassword = null)
        {
            try
            {
                var fileJson = File.ReadAllText(filePath);
                var fileData = JsonSerializer.Deserialize<JsonElement>(fileJson);

                var version = fileData.GetProperty("Version").GetInt32();
                var fileSalt = fileData.GetProperty("Salt").GetString();
                var encryptedData = fileData.GetProperty("Data").GetString();

                if (string.IsNullOrEmpty(fileSalt) || string.IsNullOrEmpty(encryptedData))
                    return "Invalid backup file";

                var importKey = EncryptionService.DeriveKey(exportPassword ?? masterPassword, fileSalt);
                var decrypted = EncryptionService.Decrypt(encryptedData, importKey);

                if (string.IsNullOrEmpty(decrypted))
                    return "Invalid export password";

                var importData = JsonSerializer.Deserialize<VaultData>(decrypted);
                if (importData == null)
                    return "Invalid backup data";

                foreach (var entry in importData.Entries)
                {
                    if (!string.IsNullOrEmpty(entry.EncryptedPassword))
                    {
                        var decryptedPassword = DecryptPassword(entry.EncryptedPassword);
                        entry.EncryptedPassword = decryptedPassword;
                    }
                }

                foreach (var entry in importData.Entries)
                {
                    AddEntry(entry);
                }

                return null;
            }
            catch (Exception ex)
            {
                return $"Import failed: {ex.Message}";
            }
        }

        private void SaveVault()
        {
            if (_vaultData == null) return;

            var directory = Path.GetDirectoryName(VaultPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(_vaultData, JsonOptions);
            File.WriteAllText(VaultPath, json);
        }

        private VaultData? LoadVault()
        {
            if (!File.Exists(VaultPath)) return null;

            var json = File.ReadAllText(VaultPath);
            return JsonSerializer.Deserialize<VaultData>(json);
        }
    }
}
