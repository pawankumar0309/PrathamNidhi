using System.Globalization;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of IDayLockRepository.</summary>
public sealed class SqlCipherDayLockRepository(AppDbContext dbContext) : IDayLockRepository
{
    public async Task<int> LockPastBillsAsync(string currentLocalDate, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Bill SET IsLocked = 1 WHERE BillDateLocal < $today AND IsLocked = 0;";
        cmd.Parameters.AddWithValue("$today", currentLocalDate);
        return await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<Bill?> GetBillByIdAsync(string billId, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT BillId, BillNumber, BillType, PaymentMode, PartyId, TotalAmount, CashAmount, UdhaarAmount,
                   RefBillId, BillDateLocal, IsLocked, IsActive, CreatedByUserId, OriginDeviceId, CreatedAtUtc
            FROM Bill WHERE BillId = $id;
            """;
        cmd.Parameters.AddWithValue("$id", billId);
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        return await r.ReadAsync(cancellationToken) ? MapBill(r) : null;
    }

    public async Task SoftDeleteBillAsync(string billId, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Bill SET IsActive = 0 WHERE BillId = $id;";
        cmd.Parameters.AddWithValue("$id", billId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Bill MapBill(SqliteDataReader r) => new()
    {
        BillId = r.GetString(0),
        BillNumber = r.GetString(1),
        BillType = Enum.Parse<BillType>(r.GetString(2).Replace("_", string.Empty), ignoreCase: true),
        PaymentMode = Enum.Parse<PaymentMode>(r.GetString(3), ignoreCase: true),
        PartyId = r.IsDBNull(4) ? null : r.GetString(4),
        TotalAmount = r.GetDouble(5),
        CashAmount = r.GetDouble(6),
        UdhaarAmount = r.GetDouble(7),
        RefBillId = r.IsDBNull(8) ? null : r.GetString(8),
        BillDateLocal = r.GetString(9),
        IsLocked = r.GetInt32(10) == 1,
        IsActive = r.GetInt32(11) == 1,
        CreatedByUserId = r.GetString(12),
        OriginDeviceId = r.GetString(13),
        CreatedAtUtc = DateTime.Parse(r.GetString(14), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
    };
}
