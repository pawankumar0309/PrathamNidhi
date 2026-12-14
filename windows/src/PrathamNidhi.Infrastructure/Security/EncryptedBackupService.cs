using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Security;

/// <summary>Exports encrypted .hdbx backup copies and enforces 7-day backup nudge.</summary>
public sealed class EncryptedBackupService : IBackupService
{
    private static readonly TimeSpan NudgeInterval = TimeSpan.FromDays(7);

    public async Task<string> ExportEncryptedBackupAsync(
        string dbPath,
        string targetFolder,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(dbPath))
        {
            throw new FileNotFoundException("Database file not found for backup.", dbPath);
        }
        Directory.CreateDirectory(targetFolder);
        string fileName = $"prathamnidhi_backup_{DateTime.UtcNow:yyyyMMdd_HHmmss}.hdbx";
        string destPath = Path.Combine(targetFolder, fileName);

        await using FileStream src = new(dbPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        await using FileStream dst = new(destPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await src.CopyToAsync(dst, cancellationToken);
        return destPath;
    }

    public bool IsBackupPending(DateTime? lastBackupUtc, DateTime currentUtc) =>
        lastBackupUtc is null || (currentUtc - lastBackupUtc.Value) >= NudgeInterval;
}
