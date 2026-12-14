namespace PrathamNidhi.Core.Entities;

/// <summary>Append-only audit record stored in ActivityLog.</summary>
public sealed class ActivityLog
{
    public string ActivityId { get; init; } = Guid.NewGuid().ToString("N");
    public required string EventType { get; init; }
    public required string EntityTable { get; init; }
    public required string EntityId { get; init; }
    public string DetailsJson { get; init; } = "{}";
    public required string ActorUserId { get; init; }
    public required string DeviceId { get; init; }
    public DateTime EventAtUtc { get; init; } = DateTime.UtcNow;
}
