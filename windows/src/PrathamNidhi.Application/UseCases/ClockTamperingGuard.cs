using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Detects manual system clock rollback against ActivityLog timestamps.</summary>
public sealed class ClockTamperingGuard(IActivityLogRepository activityLog)
{
    private static readonly TimeSpan AllowedClockDrift = TimeSpan.FromMinutes(2);

    public async Task<AppErrorCode> CheckClockAsync(
        DateTime currentUtc,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        DateTime? latestUtc = await activityLog.GetLatestEventUtcAsync(cancellationToken);
        if (latestUtc is null || currentUtc >= latestUtc.Value - AllowedClockDrift)
        {
            return AppErrorCode.None;
        }

        await activityLog.AppendAsync(new ActivityLog
        {
            EventType = "CLOCK_TAMPERING",
            EntityTable = "SystemClock",
            EntityId = deviceId,
            DetailsJson = $"{{\"clockUtc\":\"{currentUtc:O}\",\"latestUtc\":\"{latestUtc:O}\"}}",
            ActorUserId = actorUserId,
            DeviceId = deviceId,
            EventAtUtc = latestUtc.Value
        }, cancellationToken);

        return AppErrorCode.ClockTampering;
    }
}
