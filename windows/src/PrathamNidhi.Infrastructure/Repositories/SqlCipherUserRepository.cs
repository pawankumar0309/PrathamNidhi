using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of IUserRepository.</summary>
public sealed class SqlCipherUserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task CreateUserAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO AppUser (UserId, FullName, Role, PinHash, PreferredLocale, IsActive, CreatedAtUtc)
            VALUES ($id, $name, $role, $pin, $locale, $active, $created);
            """;
        cmd.Parameters.AddWithValue("$id", user.UserId);
        cmd.Parameters.AddWithValue("$name", user.FullName);
        cmd.Parameters.AddWithValue("$role", user.Role.ToString().ToUpperInvariant());
        cmd.Parameters.AddWithValue("$pin", user.PinHash);
        cmd.Parameters.AddWithValue("$locale", user.PreferredLocale);
        cmd.Parameters.AddWithValue("$active", user.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", user.CreatedAtUtc.ToString("O"));
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<AppUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT UserId, FullName, Role, PinHash, PreferredLocale, IsActive, CreatedAtUtc FROM AppUser WHERE UserId = $id;";
        cmd.Parameters.AddWithValue("$id", userId);

        await using SqliteDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapUser(reader) : null;
    }

    public async Task<IReadOnlyList<AppUser>> GetActiveStaffAsync(CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT UserId, FullName, Role, PinHash, PreferredLocale, IsActive, CreatedAtUtc FROM AppUser WHERE Role = 'STAFF' AND IsActive = 1 ORDER BY CreatedAtUtc DESC;";
        await using SqliteDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        List<AppUser> list = [];
        while (await reader.ReadAsync(cancellationToken)) { list.Add(MapUser(reader)); }
        return list;
    }

    public async Task DeactivateUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE AppUser SET IsActive = 0 WHERE UserId = $id;";
        cmd.Parameters.AddWithValue("$id", userId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static AppUser MapUser(SqliteDataReader reader) => new()
    {
        UserId = reader.GetString(0),
        FullName = reader.GetString(1),
        Role = Enum.Parse<UserRole>(reader.GetString(2), ignoreCase: true),
        PinHash = reader.GetString(3),
        PreferredLocale = reader.GetString(4),
        IsActive = reader.GetInt32(5) == 1,
        CreatedAtUtc = DateTime.Parse(reader.GetString(6), null, System.Globalization.DateTimeStyles.RoundtripKind)
    };
}
