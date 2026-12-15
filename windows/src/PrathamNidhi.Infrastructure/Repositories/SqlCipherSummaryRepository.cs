using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of ISummaryRepository with automatic opening carry-forward and role-isolated profit hiding.</summary>
public sealed class SqlCipherSummaryRepository(AppDbContext dbContext) : ISummaryRepository
{
    public async Task<BusinessSummary> GetSummaryAsync(
        string fromDate,
        string toDate,
        bool includePurchaseAndProfit,
        CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        double opening = await ReadOpeningBalanceAsync(conn, fromDate, cancellationToken);
        (double periodCashNet, double sales, double purchases, double expenses, double upiTotal) = await ReadTotalsAsync(conn, fromDate, toDate, cancellationToken);
        double receivables = await ReadReceivablesAsync(conn, cancellationToken);

        double netProfit = includePurchaseAndProfit ? sales - purchases - expenses : 0;
        return new BusinessSummary(
            opening + periodCashNet,
            sales,
            includePurchaseAndProfit ? purchases : 0,
            expenses,
            netProfit,
            receivables,
            upiTotal,
            opening);
    }

    private static async Task<double> ReadOpeningBalanceAsync(SqliteConnection conn, string fromDate, CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT
              COALESCE(SUM(CASE WHEN BillType IN ('SALE','MONEY_IN','GALLA_IN') THEN CashAmount ELSE 0 END), 0)
              - COALESCE(SUM(CASE WHEN BillType IN ('PURCHASE','EXPENSE','MONEY_OUT','GALLA_OUT') THEN CashAmount ELSE 0 END), 0)
            FROM Bill WHERE IsActive = 1 AND BillDateLocal < $from;
            """;
        cmd.Parameters.AddWithValue("$from", fromDate);
        object? val = await cmd.ExecuteScalarAsync(ct);
        return val is null or DBNull ? 0 : Convert.ToDouble(val);
    }

    private static async Task<(double CashInHand, double Sales, double Purchases, double Expenses, double UpiTotal)> ReadTotalsAsync(
        SqliteConnection conn, string fromDate, string toDate, CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT
              COALESCE(SUM(CASE WHEN BillType IN ('SALE','MONEY_IN','GALLA_IN') THEN CashAmount ELSE 0 END), 0)
              - COALESCE(SUM(CASE WHEN BillType IN ('PURCHASE','EXPENSE','MONEY_OUT','GALLA_OUT','ADJUSTMENT') THEN CashAmount ELSE 0 END), 0),
              COALESCE(SUM(CASE WHEN BillType = 'SALE' THEN TotalAmount ELSE 0 END), 0)
              - COALESCE(SUM(CASE WHEN BillType = 'ADJUSTMENT' THEN TotalAmount ELSE 0 END), 0),
              COALESCE(SUM(CASE WHEN BillType = 'PURCHASE' THEN TotalAmount ELSE 0 END), 0),
              COALESCE(SUM(CASE WHEN BillType = 'EXPENSE' THEN TotalAmount ELSE 0 END), 0),
              COALESCE(SUM(CASE WHEN BillType IN ('SALE','MONEY_IN','GALLA_IN') AND PaymentMode = 'UPI' THEN CashAmount ELSE 0 END), 0)
              - COALESCE(SUM(CASE WHEN BillType = 'ADJUSTMENT' AND PaymentMode = 'UPI' THEN CashAmount ELSE 0 END), 0)
            FROM Bill WHERE IsActive = 1 AND BillDateLocal BETWEEN $from AND $to;
            """;
        cmd.Parameters.AddWithValue("$from", fromDate);
        cmd.Parameters.AddWithValue("$to", toDate);
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? (r.GetDouble(0), r.GetDouble(1), r.GetDouble(2), r.GetDouble(3), r.GetDouble(4)) : (0, 0, 0, 0, 0);
    }

    private static async Task<double> ReadReceivablesAsync(SqliteConnection conn, CancellationToken ct)
    {
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(CASE WHEN UdhaarBalance > 0 THEN UdhaarBalance ELSE 0 END), 0) FROM Customer WHERE IsActive = 1;";
        object? result = await cmd.ExecuteScalarAsync(ct);
        return result is null or DBNull ? 0 : Convert.ToDouble(result);
    }
}
