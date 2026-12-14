using PrathamNidhi.Core.Entities;

namespace PrathamNidhi.Core.Interfaces;

/// <summary>Encrypted SyncQueue persistence contract.</summary>
public interface ISyncQueueRepository
{
    Task EnqueueAsync(SyncQueueItem item, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SyncQueueItem>> GetPendingOrderedAsync(CancellationToken cancellationToken = default);
    Task MarkAckedAsync(string queueId, CancellationToken cancellationToken = default);
}

/// <summary>Offline backup export and 7-day reminder check contract.</summary>
public interface IBackupService
{
    Task<string> ExportEncryptedBackupAsync(string dbPath, string targetFolder, CancellationToken cancellationToken = default);
    bool IsBackupPending(DateTime? lastBackupUtc, DateTime currentUtc);
}
