using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Manages encrypted offline backup, 7-day BACKUP_PENDING nudge, and SyncQueue.</summary>
public sealed class BackupAndSyncUseCase(
    IBackupService backupService,
    ISyncQueueRepository syncQueueRepository,
    IActivityLogRepository activityLog)
{
    public AppErrorCode CheckBackupStatus(DateTime? lastBackupUtc, DateTime currentUtc) =>
        backupService.IsBackupPending(lastBackupUtc, currentUtc)
            ? AppErrorCode.BackupPending
            : AppErrorCode.None;

    public async Task<string> ExportBackupAsync(
        string dbPath,
        string usbOrLocalFolder,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        string backupPath = await backupService.ExportEncryptedBackupAsync(dbPath, usbOrLocalFolder, cancellationToken);
        await activityLog.AppendAsync(new ActivityLog
        {
            EventType = "BACKUP_EXPORT",
            EntityTable = "Database",
            EntityId = Path.GetFileName(backupPath),
            ActorUserId = actorUserId,
            DeviceId = deviceId
        }, cancellationToken);
        return backupPath;
    }

    public Task EnqueueEncryptedDeltaAsync(
        byte[] encryptedPayload,
        long logicalClock,
        string originDeviceId,
        CancellationToken cancellationToken = default)
    {
        if (encryptedPayload.Length == 0)
        {
            throw new ArgumentException("Encrypted sync payload cannot be empty.", nameof(encryptedPayload));
        }

        return syncQueueRepository.EnqueueAsync(new SyncQueueItem
        {
            PayloadCipher = encryptedPayload,
            LogicalClock = logicalClock,
            OriginDeviceId = originDeviceId
        }, cancellationToken);
    }
}
