using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher auto-learn Item and last-10 ItemRateHistory repository.</summary>
public sealed class SqlCipherItemRepository(AppDbContext dbContext) : IItemRepository
{
    public async Task<CatalogItem> GetOrLearnItemAsync(
        string spokenName,
        string unit,
        double? saleRate,
        CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand find = conn.CreateCommand();
        find.CommandText = "SELECT ItemId, CanonicalName, AliasesJson, DefaultUnit, LastSaleRate FROM Item WHERE LOWER(CanonicalName) = LOWER($name) AND IsActive = 1 LIMIT 1;";
        find.Parameters.AddWithValue("$name", spokenName);

        await using SqliteDataReader r = await find.ExecuteReaderAsync(cancellationToken);
        if (await r.ReadAsync(cancellationToken))
        {
            return new CatalogItem
            {
                ItemId = r.GetString(0),
                CanonicalName = r.GetString(1),
                AliasesJson = r.GetString(2),
                DefaultUnit = r.GetString(3),
                LastSaleRate = r.IsDBNull(4) ? null : r.GetDouble(4)
            };
        }

        CatalogItem item = new() { CanonicalName = spokenName, DefaultUnit = unit, LastSaleRate = saleRate };
        await InsertItemAsync(conn, item, cancellationToken);
        return item;
    }

    public async Task RecordRateAsync(string itemId, BillType billType, double rate, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO ItemRateHistory (RateId, ItemId, BillType, Rate, RecordedAtUtc)
            VALUES ($id, $item, $type, $rate, $utc);
            DELETE FROM ItemRateHistory WHERE ItemId = $item AND RateId NOT IN (
                SELECT RateId FROM ItemRateHistory WHERE ItemId = $item ORDER BY RecordedAtUtc DESC LIMIT 10
            );
            """;
        cmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString("N"));
        cmd.Parameters.AddWithValue("$item", itemId);
        cmd.Parameters.AddWithValue("$type", billType.ToString().ToUpperInvariant());
        cmd.Parameters.AddWithValue("$rate", rate);
        cmd.Parameters.AddWithValue("$utc", DateTime.UtcNow.ToString("O"));
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<double?> GetLastRateByNameAsync(string itemName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(itemName)) { return null; }
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT LastSaleRate FROM Item WHERE LOWER(CanonicalName) = LOWER($name) AND IsActive = 1 LIMIT 1;";
        cmd.Parameters.AddWithValue("$name", itemName.Trim());
        object? val = await cmd.ExecuteScalarAsync(cancellationToken);
        return val is null || val is DBNull ? null : Convert.ToDouble(val);
    }

    public async Task<IReadOnlyList<string>> SearchItemNamesAsync(string prefix, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prefix)) { return []; }
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT CanonicalName FROM Item WHERE LOWER(CanonicalName) LIKE LOWER($q) AND IsActive = 1 ORDER BY CanonicalName LIMIT 5;";
        cmd.Parameters.AddWithValue("$q", $"{prefix.Trim()}%");
        List<string> names = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { names.Add(r.GetString(0)); }
        return names;
    }

    private static async Task InsertItemAsync(SqliteConnection conn, CatalogItem item, CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Item (ItemId, CanonicalName, AliasesJson, DefaultUnit, LastSaleRate, IsActive) VALUES ($id, $name, '[]', $unit, $rate, 1);";
        cmd.Parameters.AddWithValue("$id", item.ItemId);
        cmd.Parameters.AddWithValue("$name", item.CanonicalName);
        cmd.Parameters.AddWithValue("$unit", item.DefaultUnit);
        cmd.Parameters.AddWithValue("$rate", (object?)item.LastSaleRate ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
