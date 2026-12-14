using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Coordinates .hdbx shadow snapshots and 1-second recovery if tampered/missing.</summary>
public sealed class RecoveryCoordinatorUseCase(
    IShadowRecoveryService shadowService,
    IActivityLogRepository activityLog)
{
    public async Task<bool> EnsureHealthyOrRestoreAsync(
        string dbPath,
        string shadowFolder,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        if (File.Exists(dbPath) && new FileInfo(dbPath).Length > 0)
        {
            await shadowService.CaptureSnapshotAsync(dbPath, shadowFolder, cancellationToken);
            return true;
        }

        bool restored = await shadowService.TryRestoreLatestAsync(dbPath, shadowFolder, cancellationToken);
        if (restored)
        {
            await activityLog.AppendAsync(new ActivityLog
            {
                EventType = "SHADOW_RECOVERY",
                EntityTable = "Database",
                EntityId = Path.GetFileName(dbPath),
                ActorUserId = actorUserId,
                DeviceId = deviceId
            }, cancellationToken);
        }
        return restored;
    }
}
