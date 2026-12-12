using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Initializes the encrypted .hdbx database, owner user, and Recovery_Key.txt.</summary>
public sealed class InitDatabaseUseCase(
    IDbInitializer dbInitializer,
    IUserRepository userRepository,
    IRecoveryKeyService recoveryKeyService)
{
    public async Task<InitDatabaseResult> ExecuteAsync(
        string dbPath,
        string encryptionKey,
        string ownerName,
        string pinHash,
        string recoveryFolder,
        string locale = "en",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(encryptionKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(pinHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(recoveryFolder);

        await dbInitializer.InitializeAsync(dbPath, encryptionKey, cancellationToken);

        AppUser owner = new()
        {
            FullName = ownerName.Trim(),
            Role = UserRole.Owner,
            PinHash = pinHash,
            PreferredLocale = locale
        };
        await userRepository.CreateUserAsync(owner, cancellationToken);

        string phrase = recoveryKeyService.GenerateRecoveryPhrase();
        string keyFilePath = await recoveryKeyService.SaveRecoveryKeyFileAsync(recoveryFolder, phrase, cancellationToken);
        return new InitDatabaseResult(owner.UserId, keyFilePath, phrase);
    }
}

public sealed record InitDatabaseResult(string OwnerUserId, string RecoveryKeyPath, string RecoveryPhrase);
