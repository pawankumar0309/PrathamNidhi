using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Localization;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Utils.Security;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class Phase6DTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_6d_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private const string Key = "Phase6D-Test-Key-PrathamNidhi-2026!";

    public Phase6DTests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "phase6d.hdbx");
    }

    [Fact]
    public void SupportedLocales_ContainsAll24LanguagesWithMarwariAndUrduRtl()
    {
        Assert.Equal(24, SupportedLocales.All.Count);
        Assert.Contains(SupportedLocales.All, l => l.Code == "mwr");
        Assert.True(SupportedLocales.IsRightToLeft("ur"));
        Assert.False(SupportedLocales.IsRightToLeft("hi"));

        JsonAppTextService text = new("mwr");
        Assert.Equal("शुरू करो", text.Get("cta.get_started"));

        text.SetLocale("ur");
        Assert.Equal("شروع کریں", text.Get("cta.get_started"));

        // Any other Indian locale without dedicated JSON falls back cleanly to English
        text.SetLocale("ta");
        Assert.Equal("Get Started", text.Get("cta.get_started"));
    }

    [Fact]
    public async Task BackupAndSync_EncryptsPayload_OrdersDeterministically_AndDetects7DayNudge()
    {
        await new SqlCipherDbInitializer().InitializeAsync(_dbPath, Key);
        AppDbContext db = new(_dbPath, Key);

        EncryptedBackupService backupService = new();
        SqlCipherSyncQueueRepository syncRepo = new(db);
        BackupAndSyncUseCase useCase = new(backupService, syncRepo, new SqlCipherActivityLogRepository(db));

        DateTime now = new(2026, 12, 14, 10, 0, 0, DateTimeKind.Utc);
        Assert.Equal(AppErrorCode.BackupPending, useCase.CheckBackupStatus(null, now));
        Assert.Equal(AppErrorCode.BackupPending, useCase.CheckBackupStatus(now.AddDays(-8), now));
        Assert.Equal(AppErrorCode.None, useCase.CheckBackupStatus(now.AddDays(-2), now));

        string backupFile = await useCase.ExportBackupAsync(_dbPath, Path.Combine(_tempDir, "usb"), "U1", "WIN-01");
        Assert.True(File.Exists(backupFile));

        byte[] aesKey = RandomNumberGenerator.GetBytes(32);
        byte[] cipher2 = SyncCryptoHelper.EncryptUtf8("{\"bill\":\"B2\"}", aesKey);
        byte[] cipher1 = SyncCryptoHelper.EncryptUtf8("{\"bill\":\"B1\"}", aesKey);

        await useCase.EnqueueEncryptedDeltaAsync(cipher2, 20, "DEV-B");
        await useCase.EnqueueEncryptedDeltaAsync(cipher1, 10, "DEV-A");

        IReadOnlyList<SyncQueueItem> ordered = await syncRepo.GetPendingOrderedAsync();
        Assert.Equal(2, ordered.Count);
        Assert.Equal(10, ordered[0].LogicalClock);
        Assert.Equal("{\"bill\":\"B1\"}", SyncCryptoHelper.DecryptUtf8(ordered[0].PayloadCipher, aesKey));

        await syncRepo.MarkAckedAsync(ordered[0].QueueId);
        Assert.Single(await syncRepo.GetPendingOrderedAsync());
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDir))
        {
            try { Directory.Delete(_tempDir, recursive: true); } catch { /* ignore */ }
        }
    }
}
