using System.Globalization;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;
using PrathamNidhi.Infrastructure.Database;

namespace PrathamNidhi.Infrastructure.Repositories;

/// <summary>SQLCipher implementation of IActivityLogRepository.</summary>
public sealed class SqlCipherActivityLogRepository(AppDbContext dbContext) : IActivityLogRepository
{
    public async Task AppendAsync(ActivityLog entry, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO ActivityLog (ActivityId, EventType, EntityTable, EntityId, DetailsJson, ActorUserId, DeviceId, EventAtUtc)
            VALUES ($id, $evt, $tbl, $eid, $det, $usr, $dev, $utc);
            """;
        cmd.Parameters.AddWithValue("$id", entry.ActivityId);
        cmd.Parameters.AddWithValue("$evt", entry.EventType);
        cmd.Parameters.AddWithValue("$tbl", entry.EntityTable);
        cmd.Parameters.AddWithValue("$eid", entry.EntityId);
        cmd.Parameters.AddWithValue("$det", entry.DetailsJson);
        cmd.Parameters.AddWithValue("$usr", entry.ActorUserId);
        cmd.Parameters.AddWithValue("$dev", entry.DeviceId);
        cmd.Parameters.AddWithValue("$utc", entry.EventAtUtc.ToString("O"));
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<DateTime?> GetLatestEventUtcAsync(CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT MAX(EventAtUtc) FROM ActivityLog;";
        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        if (result is null or DBNull)
        {
            return null;
        }
        return DateTime.Parse((string)result, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }

    public async Task<IReadOnlyList<ActivityLog>> GetRecentAsync(int limit = 20, CancellationToken cancellationToken = default)
    {
        await using SqliteConnection conn = await dbContext.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT ActivityId, EventType, EntityTable, EntityId, DetailsJson, ActorUserId, DeviceId, EventAtUtc FROM ActivityLog ORDER BY EventAtUtc DESC LIMIT $lim;";
        cmd.Parameters.AddWithValue("$lim", limit);

        List<ActivityLog> items = [];
        await using SqliteDataReader r = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await r.ReadAsync(cancellationToken))
        {
            items.Add(MapLog(r));
        }
        return items;
    }

    private static ActivityLog MapLog(SqliteDataReader r) => new()
    {
        ActivityId = r.GetString(0),
        EventType = r.GetString(1),
        EntityTable = r.GetString(2),
        EntityId = r.GetString(3),
        DetailsJson = r.GetString(4),
        ActorUserId = r.GetString(5),
        DeviceId = r.GetString(6),
        EventAtUtc = DateTime.Parse(r.GetString(7), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
    };
}
