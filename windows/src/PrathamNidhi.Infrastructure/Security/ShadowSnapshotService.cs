using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Security;

/// <summary>Creates read-only shadow snapshots of .hdbx and restores in &lt; 1 sec.</summary>
public sealed class ShadowSnapshotService : IShadowRecoveryService
{
    public async Task<string> CaptureSnapshotAsync(
        string dbPath,
        string shadowFolder,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(dbPath))
        {
            throw new FileNotFoundException("Cannot snapshot missing .hdbx file.", dbPath);
        }

        Directory.CreateDirectory(shadowFolder);
        string snapPath = Path.Combine(shadowFolder, $"shadow_{DateTime.UtcNow:yyyyMMdd_HHmmssfff}.hdbx.bak");
        await using (FileStream src = new(dbPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        await using (FileStream dst = new(snapPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await src.CopyToAsync(dst, cancellationToken);
        }
        File.SetAttributes(snapPath, FileAttributes.ReadOnly);
        return snapPath;
    }

    public async Task<bool> TryRestoreLatestAsync(
        string dbPath,
        string shadowFolder,
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(shadowFolder))
        {
            return false;
        }
        string? latest = Directory.GetFiles(shadowFolder, "shadow_*.hdbx.bak")
            .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();
        if (latest is null)
        {
            return false;
        }

        string? dir = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrWhiteSpace(dir)) { Directory.CreateDirectory(dir); }
        TryDeleteIfExists(dbPath + "-wal");
        TryDeleteIfExists(dbPath + "-shm");

        await using FileStream src = new(latest, FileMode.Open, FileAccess.Read, FileShare.Read);
        await using FileStream dst = new(dbPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await src.CopyToAsync(dst, cancellationToken);
        return true;
    }

    private static void TryDeleteIfExists(string path)
    {
        if (File.Exists(path)) { File.Delete(path); }
    }
}
