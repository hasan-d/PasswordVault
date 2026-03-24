# PasswordVault

A secure, lightweight password manager built with C# and WPF.

![PasswordVault](screenshot.png)

## Features

- **AES-256 Encryption** - Military-grade encryption for all stored passwords
- **Master Password** - PBKDF2 hashing with 100,000 iterations for vault security
- **Password Generator** - Customizable secure password generator (8-64 characters)
- **Auto-Lock** - Configurable auto-lock timer (1/5/15/30 minutes)
- **Export/Import** - Encrypted backup system with separate password protection
- **Categories** - Organize passwords by: General, Social, Work, Finance, Shopping, Other
- **Search** - Quick search across all entries
- **Clipboard Security** - Auto-clears clipboard 30 seconds after copying passwords
- **Brute-Force Protection** - Locks vault for 5 minutes after 5 failed attempts
- **Dark Theme** - Modern, easy-on-the-eyes interface

## Security

| Feature | Implementation |
|---------|---------------|
| Encryption | AES-256-CBC |
| Key Derivation | PBKDF2 (100,000 iterations) |
| Hash Algorithm | SHA-256 |
| Salt Size | 256 bits |
| IV | Random per encryption |

## Installation

### Prerequisites
- Windows 10/11
- .NET 8.0 Runtime (or use self-contained version)

### Build from Source
```bash
git clone https://github.com/yourusername/PasswordVault.git
cd PasswordVault
dotnet build -c Release
dotnet run
```

### Publish Self-Contained
```bash
dotnet publish -c Release -r win-x86 --self-contained
```

## Usage

### Creating a Vault
1. Launch PasswordVault
2. Enter a master password (min. 8 characters)
3. Confirm your password
4. Click "Create Vault"

### Adding Passwords
1. Click "Add New"
2. Fill in: Title, Username/Email, Password
3. Optionally add: URL, Category, Notes
4. Click "Save"

### Generating Passwords
1. Click "Generate" button
2. Adjust length (8-64 characters)
3. Toggle character types: Uppercase, Numbers, Symbols
4. Click "Use This" to copy to clipboard

### Exporting Vault
1. Click "Export"
2. Choose location and filename
3. Set an export password (keep this safe!)
4. Backup file saved as `.pvbak`

### Importing Passwords
1. Click "Import"
2. Select your `.pvbak` backup file
3. Enter your master password
4. Enter the export password used during backup
5. Entries will be added to your vault

## File Location

Vault data is stored securely at:
```
%APPDATA%\PasswordVault\vault.dat
```

## Project Structure

```
PasswordVault/
├── Models/
│   ├── PasswordEntry.cs      # Password entry data model
│   └── VaultData.cs         # Vault storage model
├── Services/
│   ├── EncryptionService.cs  # AES-256 encryption/decryption
│   ├── VaultService.cs      # Vault CRUD operations
│   └── PasswordGeneratorService.cs  # Password generation
├── Views/
│   ├── EntryWindow.xaml     # Add/Edit entry dialog
│   ├── PasswordGeneratorWindow.xaml  # Password generator
│   ├── ExportPasswordDialog.xaml  # Export password dialog
│   └── ImportDialog.xaml    # Import password dialog
├── MainWindow.xaml          # Main application window
└── App.xaml                # Application entry point
```

## Technology Stack

- **Language**: C# 12
- **Framework**: .NET 8.0 / WPF
- **Encryption**: System.Security.Cryptography
- **Pattern**: MVVM-lite

## License

MIT License - Feel free to use, modify, and distribute.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

---

*Built as a portfolio project demonstrating secure software development practices.*
