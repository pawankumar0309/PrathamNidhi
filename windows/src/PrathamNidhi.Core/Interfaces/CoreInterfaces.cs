namespace PrathamNidhi.Core.Interfaces;

using PrathamNidhi.Core.Entities;

/// <summary>Database-agnostic initializer so Core/Application stay independent of SQLCipher.</summary>
public interface IDbInitializer
{
    Task InitializeAsync(string dbPath, string encryptionKey, CancellationToken cancellationToken = default);
}

/// <summary>Database-agnostic Bill persistence contract.</summary>
public interface IBillRepository
{
    Task SaveBillAsync(Bill bill, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bill>> GetBillsByDateAsync(string localDate, bool includePurchaseRates, CancellationToken cancellationToken = default);
}

/// <summary>Database-agnostic User persistence contract.</summary>
public interface IUserRepository
{
    Task CreateUserAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<AppUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
}

/// <summary>Generates and stores the 24-word Recovery_Key.txt offline.</summary>
public interface IRecoveryKeyService
{
    string GenerateRecoveryPhrase();
    Task<string> SaveRecoveryKeyFileAsync(string targetDirectory, string recoveryPhrase, CancellationToken cancellationToken = default);
}

/// <summary>Centralized localization &amp; message provider (zero hardcoded UI strings).</summary>
public interface IAppTextService
{
    string CurrentLocale { get; }
    void SetLocale(string locale);
    string Get(string key);
}
