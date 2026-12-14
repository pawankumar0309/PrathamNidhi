using System.Globalization;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of ICustomerRepository.</summary>
public sealed class SqlCipherCustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public async Task<Customer> GetOrCreateByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand find = conn.CreateCommand();
        find.CommandText = "SELECT CustomerId, Name, Phone, UdhaarBalance, IsActive, UpdatedAtUtc FROM Customer WHERE LOWER(Name) = LOWER($name) AND IsActive = 1 LIMIT 1;";
        find.Parameters.AddWithValue("$name", name);

        await using SqliteDataReader r = await find.ExecuteReaderAsync(cancellationToken);
        if (await r.ReadAsync(cancellationToken))
        {
            return MapCustomer(r);
        }

        Customer created = new() { Name = name };
        await InsertCustomerAsync(conn, created, cancellationToken);
        return created;
    }

    public async Task AddCreditAsync(string customerId, double deltaAmount, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Customer SET UdhaarBalance = UdhaarBalance + $delta, UpdatedAtUtc = $utc WHERE CustomerId = $id;";
        cmd.Parameters.AddWithValue("$delta", deltaAmount);
        cmd.Parameters.AddWithValue("$utc", DateTime.UtcNow.ToString("O"));
        cmd.Parameters.AddWithValue("$id", customerId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetReceivablesAsync(CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT CustomerId, Name, Phone, UdhaarBalance, IsActive, UpdatedAtUtc FROM Customer WHERE IsActive = 1 AND UdhaarBalance > 0 ORDER BY UdhaarBalance DESC;";

        List<Customer> list = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { list.Add(MapCustomer(r)); }
        return list;
    }

    public async Task<IReadOnlyList<string>> SearchNamesAsync(string prefix, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prefix)) { return []; }
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Name FROM Customer WHERE LOWER(Name) LIKE LOWER($q) AND IsActive = 1 ORDER BY Name LIMIT 5;";
        cmd.Parameters.AddWithValue("$q", $"{prefix.Trim()}%");
        List<string> names = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { names.Add(r.GetString(0)); }
        return names;
    }

    private static async Task InsertCustomerAsync(SqliteConnection conn, Customer c, CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Customer (CustomerId, Name, Phone, UdhaarBalance, IsActive, UpdatedAtUtc) VALUES ($id, $name, $phone, 0, 1, $utc);";
        cmd.Parameters.AddWithValue("$id", c.CustomerId);
        cmd.Parameters.AddWithValue("$name", c.Name);
        cmd.Parameters.AddWithValue("$phone", (object?)c.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$utc", c.UpdatedAtUtc.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static Customer MapCustomer(SqliteDataReader r) => new()
    {
        CustomerId = r.GetString(0),
        Name = r.GetString(1),
        Phone = r.IsDBNull(2) ? null : r.GetString(2),
        UdhaarBalance = r.GetDouble(3),
        IsActive = r.GetInt32(4) == 1,
        UpdatedAtUtc = DateTime.Parse(r.GetString(5), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
    };
}
