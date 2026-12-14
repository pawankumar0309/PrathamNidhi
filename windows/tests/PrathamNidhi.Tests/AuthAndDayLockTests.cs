using Microsoft.Data.Sqlite;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Utils.Security;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class AuthAndDayLockTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_6b_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private const string Key = "Phase6B-Test-Key-PrathamNidhi-2026!";

    public AuthAndDayLockTests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "phase6b.hdbx");
    }

    [Fact]
    public async Task OwnerLogin_LocksOutAfterFiveWrongPins_AndUnlocksWithRecoveryPhrase()
    {
        AppDbContext db = new(_dbPath, Key);
        InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
        InitDatabaseResult setup = await init.ExecuteAsync(_dbPath, Key, "Ramesh", PinHashHelper.HashPin("4829"), _tempDir, "en");

        OwnerLoginUseCase login = new(new SqlCipherAuthRepository(db), new SqlCipherActivityLogRepository(db));
        for (int i = 0; i < 5; i++)
        {
            LoginResult fail = await login.LoginAsync("9999", "WIN-01");
            Assert.False(fail.Success);
            Assert.Equal(AppErrorCode.PinFailed, fail.ErrorCode);
        }

        Assert.True(login.IsLockedOut);
        Assert.False(login.TryUnlockWithRecoveryPhrase("wrong phrase", setup.RecoveryPhrase));
        Assert.True(login.TryUnlockWithRecoveryPhrase(setup.RecoveryPhrase, setup.RecoveryPhrase));
        Assert.False(login.IsLockedOut);

        LoginResult ok = await login.LoginAsync("4829", "WIN-01");
        Assert.True(ok.Success);
        Assert.Equal(UserRole.Owner, ok.User?.Role);
    }

    [Fact]
    public async Task ClockTamperingGuard_DetectsClockRollback()
    {
        await new SqlCipherDbInitializer().InitializeAsync(_dbPath, Key);
        AppDbContext db = new(_dbPath, Key);
        SqlCipherActivityLogRepository logRepo = new(db);

        DateTime recordedUtc = new(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);
        await logRepo.AppendAsync(new ActivityLog
        {
            EventType = "CREATE",
            EntityTable = "Bill",
            EntityId = "B1",
            ActorUserId = "U1",
            DeviceId = "WIN-01",
            EventAtUtc = recordedUtc
        });

        ClockTamperingGuard guard = new(logRepo);
        AppErrorCode normal = await guard.CheckClockAsync(recordedUtc.AddMinutes(5), "U1", "WIN-01");
        AppErrorCode tampered = await guard.CheckClockAsync(recordedUtc.AddDays(-1), "U1", "WIN-01");

        Assert.Equal(AppErrorCode.None, normal);
        Assert.Equal(AppErrorCode.ClockTampering, tampered);
    }

    [Fact]
    public async Task DayLock_BlocksPastDelete_AllowsCurrentSoftDeleteAndAdjustment()
    {
        AppDbContext db = new(_dbPath, Key);
        InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
        InitDatabaseResult setup = await init.ExecuteAsync(_dbPath, Key, "Ramesh", PinHashHelper.HashPin("4829"), _tempDir, "en");

        SqlCipherBillRepository billRepo = new(db);
        Bill pastBill = new()
        {
            BillNumber = "B-100",
            BillType = BillType.Sale,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = 500,
            CashAmount = 500,
            BillDateLocal = "2026-12-13",
            CreatedByUserId = setup.OwnerUserId,
            OriginDeviceId = "WIN-01"
        };
        Bill todayBill = new()
        {
            BillNumber = "B-101",
            BillType = BillType.Sale,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = 200,
            CashAmount = 200,
            BillDateLocal = "2026-12-14",
            CreatedByUserId = setup.OwnerUserId,
            OriginDeviceId = "WIN-01"
        };
        await billRepo.SaveBillAsync(pastBill);
        await billRepo.SaveBillAsync(todayBill);

        SqlCipherDayLockRepository dayLockRepo = new(db);
        SqlCipherActivityLogRepository logRepo = new(db);
        DayLockAndAdjustmentUseCase useCase = new(dayLockRepo, billRepo, logRepo);

        int locked = await useCase.LockPastDaysAsync("2026-12-14", setup.OwnerUserId, "WIN-01");
        Assert.Equal(1, locked);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.SoftDeleteTodayBillAsync(pastBill.BillId, "2026-12-14", setup.OwnerUserId, "WIN-01"));

        await useCase.SoftDeleteTodayBillAsync(todayBill.BillId, "2026-12-14", setup.OwnerUserId, "WIN-01");
        Bill? deleted = await dayLockRepo.GetBillByIdAsync(todayBill.BillId);
        Assert.False(deleted?.IsActive);

        string adjId = await useCase.CreateAdjustmentAsync(pastBill.BillId, -50, "2026-12-14", setup.OwnerUserId, "WIN-01");
        Bill? adj = await dayLockRepo.GetBillByIdAsync(adjId);
        Assert.Equal(BillType.Adjustment, adj?.BillType);
        Assert.Equal(pastBill.BillId, adj?.RefBillId);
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
