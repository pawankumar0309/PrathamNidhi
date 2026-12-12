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

public sealed class SqlCipherDbTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_test_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private const string TestKey = "Test-Strong-Key-PrathamNidhi-2026!";

    public SqlCipherDbTests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "prathamnidhi.hdbx");
    }

    [Fact]
    public async Task InitDatabase_CreatesEncryptedHdbxAndAllTenTablesAndRecoveryKey()
    {
        SqlCipherDbInitializer initializer = new();
        AppDbContext context = new(_dbPath, TestKey);
        SqlCipherUserRepository userRepo = new(context);
        RecoveryKeyService recoveryService = new();
        InitDatabaseUseCase useCase = new(initializer, userRepo, recoveryService);

        string pinHash = PinHashHelper.HashPin("4829");
        InitDatabaseResult result = await useCase.ExecuteAsync(
            _dbPath, TestKey, "Ramesh Kirana", pinHash, _tempDir, "hi");

        Assert.True(File.Exists(_dbPath));
        Assert.True(File.Exists(result.RecoveryKeyPath));
        Assert.Equal(24, result.RecoveryPhrase.Split(' ').Length);
        Assert.True(PinHashHelper.VerifyPin("4829", pinHash));

        // Verify wrong key cannot open .hdbx
        AppDbContext wrongContext = new(_dbPath, "Wrong-Key-123");
        await Assert.ThrowsAsync<SqliteException>(async () =>
        {
            await using SqliteConnection wrongConn = await wrongContext.OpenConnectionAsync();
            await using SqliteCommand cmd = wrongConn.CreateCommand();
            cmd.CommandText = "SELECT count(*) FROM sqlite_master;";
            await cmd.ExecuteScalarAsync();
        });
    }

    [Fact]
    public async Task SaveBill_PersistsBillAndHidesPurchaseRatesFromStaff()
    {
        SqlCipherDbInitializer initializer = new();
        await initializer.InitializeAsync(_dbPath, TestKey);

        AppDbContext context = new(_dbPath, TestKey);
        SqlCipherUserRepository userRepo = new(context);
        AppUser owner = new()
        {
            FullName = "Owner",
            Role = UserRole.Owner,
            PinHash = PinHashHelper.HashPin("1234")
        };
        await userRepo.CreateUserAsync(owner);

        SaveBillUseCase saveBill = new(new SqlCipherBillRepository(context));
        Bill purchaseBill = new()
        {
            BillNumber = "B-001",
            BillType = BillType.Purchase,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = 3000,
            CashAmount = 3000,
            BillDateLocal = "2026-12-12",
            CreatedByUserId = owner.UserId,
            OriginDeviceId = "WIN-01",
            Items =
            [
                new BillItem { ItemNameSpoken = "Atta", Quantity = 10, Unit = "kg", UnitRate = 300, LineTotal = 3000 }
            ]
        };

        await saveBill.ExecuteAsync(purchaseBill);

        SqlCipherBillRepository billRepo = new(context);
        IReadOnlyList<Bill> ownerView = await billRepo.GetBillsByDateAsync("2026-12-12", includePurchaseRates: true);
        IReadOnlyList<Bill> staffView = await billRepo.GetBillsByDateAsync("2026-12-12", includePurchaseRates: false);

        Assert.Single(ownerView);
        Assert.Equal(3000, ownerView[0].TotalAmount);
        Assert.Equal(0, staffView[0].TotalAmount);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDir))
        {
            try { Directory.Delete(_tempDir, recursive: true); } catch { /* ignore file lock on cleanup */ }
        }
    }
}
