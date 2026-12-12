using System.Security.Cryptography;

namespace PrathamNidhi.Infrastructure.Security;

/// <summary>Generates a 24-word offline recovery phrase and saves Recovery_Key.txt.</summary>
public sealed class RecoveryKeyService : Core.Interfaces.IRecoveryKeyService
{
    private static readonly string[] Words =
    [
        "pratham", "nidhi", "saffron", "galla", "mandi", "khata", "udhaar", "shakti",
        "suraksha", "bharat", "kiran", "lakshmi", "dharma", "satya", "mitra", "sahaj",
        "amrit", "jyoti", "kamal", "surya", "chandra", "tulsi", "neem", "peepal",
        "ganga", "yamuna", "kaveri", "narmada", "aravalli", "himalaya", "vikram", "navin"
    ];

    public string GenerateRecoveryPhrase()
    {
        string[] selected = new string[24];
        for (int i = 0; i < selected.Length; i++)
        {
            selected[i] = Words[RandomNumberGenerator.GetInt32(Words.Length)];
        }
        return string.Join(' ', selected);
    }

    public async Task<string> SaveRecoveryKeyFileAsync(
        string targetDirectory,
        string recoveryPhrase,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(targetDirectory);
        string filePath = Path.Combine(targetDirectory, "Recovery_Key.txt");
        string content = $"""
            PrathamNidhi — 24-Word Offline Recovery Key
            Keep this file safely on a private USB pen-drive. Never share it.
            Generated (UTC): {DateTime.UtcNow:O}

            {recoveryPhrase}
            """;
        await File.WriteAllTextAsync(filePath, content, cancellationToken);
        return filePath;
    }
}
