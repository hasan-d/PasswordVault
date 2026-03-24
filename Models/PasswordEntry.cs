using System;
using System.Text.Json.Serialization;

namespace PasswordVault.Models
{
    public class PasswordEntry
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string EncryptedPassword { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ModifiedAt { get; set; } = DateTime.Now;

        public PasswordEntry Clone()
        {
            return new PasswordEntry
            {
                Id = this.Id,
                Title = this.Title,
                Username = this.Username,
                EncryptedPassword = this.EncryptedPassword,
                Url = this.Url,
                Notes = this.Notes,
                Category = this.Category,
                CreatedAt = this.CreatedAt,
                ModifiedAt = this.ModifiedAt
            };
        }
    }
}
