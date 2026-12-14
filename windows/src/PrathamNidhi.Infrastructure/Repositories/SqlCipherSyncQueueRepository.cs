using System.Globalization;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher SyncQueue repository with deterministic (LogicalClock, OriginDeviceId) order.</summary>
public sealed class SqlCipherSyncQueueRepository(AppDbContext dbContext) : ISyncQueueRepository
{
    public async Task EnqueueAsync(SyncQueueItem item, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO SyncQueue (QueueId, PayloadCipher, LogicalClock, OriginDeviceId, RetryCount, Status, CreatedAtUtc)
            VALUES ($id, $cipher, $clock, $dev, $retry, $status, $utc);
            """;
        cmd.Parameters.AddWithValue("$id", item.QueueId);
        cmd.Parameters.AddWithValue("$cipher", item.PayloadCipher);
        cmd.Parameters.AddWithValue("$clock", item.LogicalClock);
        cmd.Parameters.AddWithValue("$dev", item.OriginDeviceId);
        cmd.Parameters.AddWithValue("$retry", item.RetryCount);
        cmd.Parameters.AddWithValue("$status", item.Status);
        cmd.Parameters.AddWithValue("$utc", item.CreatedAtUtc.ToString("O"));
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SyncQueueItem>> GetPendingOrderedAsync(CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT QueueId, PayloadCipher, LogicalClock, OriginDeviceId, RetryCount, Status, CreatedAtUtc
            FROM SyncQueue
            WHERE Status = 'PENDING'
            ORDER BY LogicalClock ASC, OriginDeviceId ASC;
            """;

        List<SyncQueueItem> items = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken))
        {
            items.Add(new SyncQueueItem
            {
                QueueId = r.GetString(0),
                PayloadCipher = (byte[])r[1],
                LogicalClock = r.GetInt64(2),
                OriginDeviceId = r.GetString(3),
                RetryCount = r.GetInt32(4),
                Status = r.GetString(5),
                CreatedAtUtc = DateTime.Parse(r.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            });
        }
        return items;
    }

    public async Task MarkAckedAsync(string queueId, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE SyncQueue SET Status = 'ACKED' WHERE QueueId = $id;";
        cmd.Parameters.AddWithValue("$id", queueId);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}
