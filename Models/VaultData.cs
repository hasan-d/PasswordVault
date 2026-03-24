using System;
using System.Collections.Generic;

namespace PasswordVault.Models
{
    public class VaultData
    {
        public string Salt { get; set; } = string.Empty;
        public string HashedMasterPassword { get; set; } = string.Empty;
        public List<PasswordEntry> Entries { get; set; } = new();
        public int FailedAttempts { get; set; } = 0;
        public DateTime? LockedUntil { get; set; }
    }
}
