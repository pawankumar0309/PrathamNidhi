using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of IBillRepository with role-based purchase rate hiding.</summary>
public sealed class SqlCipherBillRepository(AppDbContext dbContext) : IBillRepository
{
    public async Task SaveBillAsync(Bill bill, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteTransaction tx = (SqliteTransaction)await conn.BeginTransactionAsync(cancellationToken);

        await InsertBillHeaderAsync(conn, tx, bill, cancellationToken);
        foreach (BillItem item in bill.Items)
        {
            await InsertBillItemAsync(conn, tx, item, cancellationToken);
        }
        await tx.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Bill>> GetBillsByDateAsync(
        string localDate,
        bool includePurchaseRates,
        CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = SelectBillsByDateSql;
        cmd.Parameters.AddWithValue("$date", localDate);

        List<Bill> bills = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { bills.Add(MapBill(r, includePurchaseRates)); }
        foreach (Bill bill in bills)
        {
            await PopulatePartyAndItemsAsync(conn, bill, cancellationToken);
        }
        return bills;
    }

    public async Task UpdateTodayBillAmountAsync(string billId, double newAmount, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Bill
            SET TotalAmount = $amt,
                CashAmount = CASE WHEN PaymentMode IN ('CASH','UPI') THEN $amt ELSE 0 END,
                UdhaarAmount = CASE WHEN PaymentMode = 'UDHAAR' THEN $amt ELSE 0 END,
                RefBillId = 'MODIFIED',
                CreatedAtUtc = $utc
            WHERE BillId = $id AND IsLocked = 0 AND IsActive = 1;
            UPDATE BillItem SET LineTotal = $amt, UnitRate = $amt WHERE BillId = $id;
            """;
        cmd.Parameters.AddWithValue("$amt", newAmount);
        cmd.Parameters.AddWithValue("$utc", DateTime.UtcNow.ToString("O"));
        cmd.Parameters.AddWithValue("$id", billId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task PopulatePartyAndItemsAsync(SqliteConnection conn, Bill bill, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(bill.PartyId))
        {
            await using SqliteCommand pCmd = conn.CreateCommand();
            pCmd.CommandText = "SELECT Name FROM Customer WHERE CustomerId = $pid LIMIT 1;";
            pCmd.Parameters.AddWithValue("$pid", bill.PartyId);
            object? name = await pCmd.ExecuteScalarAsync(ct);
            if (name is string s) { bill.PartyName = s; }
        }
        await using SqliteCommand iCmd = conn.CreateCommand();
        iCmd.CommandText = "SELECT LineId, ItemId, ItemNameSpoken, Quantity, Unit, UnitRate, LineTotal FROM BillItem WHERE BillId = $bid;";
        iCmd.Parameters.AddWithValue("$bid", bill.BillId);
        await using SqliteDataReader ir = await iCmd.ExecuteReaderAsync(ct);
        while (await ir.ReadAsync(ct))
        {
            bill.Items.Add(new BillItem
            {
                LineId = ir.GetString(0),
                BillId = bill.BillId,
                ItemId = ir.IsDBNull(1) ? null : ir.GetString(1),
                ItemNameSpoken = ir.GetString(2),
                Quantity = ir.GetDouble(3),
                Unit = ir.GetString(4),
                UnitRate = ir.IsDBNull(5) ? null : ir.GetDouble(5),
                LineTotal = ir.GetDouble(6)
            });
        }
    }

    public async Task<IReadOnlyList<Bill>> GetBillsByRangeAsync(
        string fromDate,
        string toDate,
        bool includePurchaseRates,
        CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT BillId, BillNumber, BillType, PaymentMode, PartyId, TotalAmount, CashAmount, UdhaarAmount,
                   RefBillId, BillDateLocal, IsLocked, IsActive, CreatedByUserId, OriginDeviceId, CreatedAtUtc
            FROM Bill WHERE BillDateLocal >= $from AND BillDateLocal <= $to AND IsActive = 1 ORDER BY BillDateLocal DESC, CreatedAtUtc DESC;
            """;
        cmd.Parameters.AddWithValue("$from", fromDate);
        cmd.Parameters.AddWithValue("$to", toDate);
        List<Bill> bills = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { bills.Add(MapBill(r, includePurchaseRates)); }
        return bills;
    }

    public async Task<IReadOnlyList<Bill>> GetBillsByPartyIdAsync(
        string partyId,
        bool includePurchaseRates,
        CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT BillId, BillNumber, BillType, PaymentMode, PartyId, TotalAmount, CashAmount, UdhaarAmount,
                   RefBillId, BillDateLocal, IsLocked, IsActive, CreatedByUserId, OriginDeviceId, CreatedAtUtc
            FROM Bill WHERE PartyId = $partyId AND IsActive = 1 ORDER BY BillDateLocal DESC, CreatedAtUtc DESC;
            """;
        cmd.Parameters.AddWithValue("$partyId", partyId);
        List<Bill> bills = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken)) { bills.Add(MapBill(r, includePurchaseRates)); }
        return bills;
    }

    private const string SelectBillsByDateSql = """
        SELECT BillId, BillNumber, BillType, PaymentMode, PartyId, TotalAmount, CashAmount, UdhaarAmount,
               RefBillId, BillDateLocal, IsLocked, IsActive, CreatedByUserId, OriginDeviceId, CreatedAtUtc
        FROM Bill WHERE BillDateLocal = $date AND IsActive = 1 ORDER BY CreatedAtUtc DESC;
        """;

    private static Bill MapBill(SqliteDataReader r, bool includePurchaseRates)
    {
        string rawType = r.GetString(2).ToUpperInvariant();
        BillType type = rawType switch
        {
            "MONEY_IN" or "GALLA_IN" => BillType.MoneyIn,
            "MONEY_OUT" or "GALLA_OUT" => BillType.MoneyOut,
            _ => Enum.Parse<BillType>(rawType, ignoreCase: true)
        };
        bool hideAmount = !includePurchaseRates && type == BillType.Purchase;
        return new Bill
        {
            BillId = r.GetString(0),
            BillNumber = r.GetString(1),
            BillType = type,
            PaymentMode = Enum.Parse<PaymentMode>(r.GetString(3), ignoreCase: true),
            PartyId = r.IsDBNull(4) ? null : r.GetString(4),
            TotalAmount = hideAmount ? 0 : r.GetDouble(5),
            CashAmount = hideAmount ? 0 : r.GetDouble(6),
            UdhaarAmount = hideAmount ? 0 : r.GetDouble(7),
            RefBillId = r.IsDBNull(8) ? null : r.GetString(8),
            BillDateLocal = r.GetString(9),
            IsLocked = r.GetInt32(10) == 1,
            IsActive = r.GetInt32(11) == 1,
            CreatedByUserId = r.GetString(12),
            OriginDeviceId = r.GetString(13),
            CreatedAtUtc = DateTime.Parse(r.GetString(14), null, System.Globalization.DateTimeStyles.RoundtripKind)
        };
    }

    private static async Task InsertBillHeaderAsync(
        SqliteConnection conn,
        SqliteTransaction tx,
        Bill bill,
        CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = InsertBillHeaderSql;
        BindBillHeaderParams(cmd, bill);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private const string InsertBillHeaderSql = """
        INSERT INTO Bill (BillId, BillNumber, BillType, PaymentMode, PartyId, TotalAmount, CashAmount, UdhaarAmount,
                          RefBillId, BillDateLocal, IsLocked, IsActive, CreatedByUserId, OriginDeviceId, CreatedAtUtc)
        VALUES ($id, $num, $type, $mode, $party, $total, $cash, $udhaar, $ref, $date, $locked, $active, $user, $dev, $utc);
        """;

    private static void BindBillHeaderParams(SqliteCommand cmd, Bill bill)
    {
        cmd.Parameters.AddWithValue("$id", bill.BillId);
        cmd.Parameters.AddWithValue("$num", bill.BillNumber);
        cmd.Parameters.AddWithValue("$type", ToDbBillType(bill.BillType));
        cmd.Parameters.AddWithValue("$mode", bill.PaymentMode.ToString().ToUpperInvariant());
        cmd.Parameters.AddWithValue("$party", (object?)bill.PartyId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$total", bill.TotalAmount);
        cmd.Parameters.AddWithValue("$cash", bill.CashAmount);
        cmd.Parameters.AddWithValue("$udhaar", bill.UdhaarAmount);
        cmd.Parameters.AddWithValue("$ref", (object?)bill.RefBillId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$date", bill.BillDateLocal);
        cmd.Parameters.AddWithValue("$locked", bill.IsLocked ? 1 : 0);
        cmd.Parameters.AddWithValue("$active", bill.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$user", bill.CreatedByUserId);
        cmd.Parameters.AddWithValue("$dev", bill.OriginDeviceId);
        cmd.Parameters.AddWithValue("$utc", bill.CreatedAtUtc.ToString("O"));
    }

    private static async Task InsertBillItemAsync(
        SqliteConnection conn,
        SqliteTransaction tx,
        BillItem item,
        CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO BillItem (LineId, BillId, ItemId, ItemNameSpoken, Quantity, Unit, UnitRate, LineTotal)
            VALUES ($id, $billId, $itemId, $name, $qty, $unit, $rate, $total);
            """;
        cmd.Parameters.AddWithValue("$id", item.LineId);
        cmd.Parameters.AddWithValue("$billId", item.BillId);
        cmd.Parameters.AddWithValue("$itemId", (object?)item.ItemId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$name", item.ItemNameSpoken);
        cmd.Parameters.AddWithValue("$qty", item.Quantity);
        cmd.Parameters.AddWithValue("$unit", item.Unit);
        cmd.Parameters.AddWithValue("$rate", (object?)item.UnitRate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$total", item.LineTotal);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static string ToDbBillType(BillType type) => type switch
    {
        BillType.MoneyIn => "MONEY_IN",
        BillType.MoneyOut => "MONEY_OUT",
        _ => type.ToString().ToUpperInvariant()
    };
}
