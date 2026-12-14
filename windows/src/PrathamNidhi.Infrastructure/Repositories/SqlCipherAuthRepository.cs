using System.Globalization;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Utils.Security;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher Owner/Staff PIN lookup and verification repository.</summary>
public sealed class SqlCipherAuthRepository(AppDbContext dbContext) : IAuthRepository
{
    public async Task<AppUser?> GetPrimaryOwnerAsync(CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT UserId, FullName, Role, PinHash, PreferredLocale, IsActive, CreatedAtUtc
            FROM AppUser WHERE Role = 'OWNER' AND IsActive = 1 LIMIT 1;
            """;
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        return await r.ReadAsync(cancellationToken) ? MapUser(r) : null;
    }

    public Task<bool> VerifyPinAsync(string plainPin, string storedHash) =>
        Task.FromResult(PinHashHelper.VerifyPin(plainPin, storedHash));

    public async Task<AppUser?> FindActiveUserByPinAsync(string plainPin, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT UserId, FullName, Role, PinHash, PreferredLocale, IsActive, CreatedAtUtc
            FROM AppUser WHERE IsActive = 1;
            """;
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken))
        {
            AppUser candidate = MapUser(r);
            if (PinHashHelper.VerifyPin(plainPin, candidate.PinHash)) { return candidate; }
        }
        return null;
    }

    private static AppUser MapUser(SqliteDataReader r) => new()
    {
        UserId = r.GetString(0),
        FullName = r.GetString(1),
        Role = Enum.Parse<UserRole>(r.GetString(2), ignoreCase: true),
        PinHash = r.GetString(3),
        PreferredLocale = r.GetString(4),
        IsActive = r.GetInt32(5) == 1,
        CreatedAtUtc = DateTime.Parse(r.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
    };
}
