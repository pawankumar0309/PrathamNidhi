using Microsoft.Data.Sqlite;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Desktop;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Localization;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Utils.Security;
using Xunit;

namespace PrathamNidhi.Tests;

[Trait("Category", "Smoke")]
public sealed class SmokeTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_smoke_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private const string SmokeKey = "Smoke-Test-PrathamNidhi-Key-2026!";

    public SmokeTests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "smoke.hdbx");
    }

    [Fact]
    public async Task EndToEndSmoke_InitTenTables_SaveSaleAndPurchase_VerifyRoleIsolation()
    {
        AppDbContext db = new(_dbPath, SmokeKey);
        InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
        InitDatabaseResult initResult = await init.ExecuteAsync(
            _dbPath, SmokeKey, "Smoke Shop", PinHashHelper.HashPin("2580"), _tempDir, "hi");

        Assert.True(File.Exists(_dbPath));
        Assert.True(File.Exists(initResult.RecoveryKeyPath));
        await AssertAllTenTablesExistAsync(db);

        SaveBillUseCase saveBill = new(new SqlCipherBillRepository(db));
        await saveBill.ExecuteAsync(CreateSampleBill("S-01", BillType.Sale, 500, initResult.OwnerUserId));
        await saveBill.ExecuteAsync(CreateSampleBill("P-01", BillType.Purchase, 350, initResult.OwnerUserId));

        SqlCipherBillRepository repo = new(db);
        IReadOnlyList<Bill> ownerBills = await repo.GetBillsByDateAsync("2026-12-12", includePurchaseRates: true);
        IReadOnlyList<Bill> staffBills = await repo.GetBillsByDateAsync("2026-12-12", includePurchaseRates: false);

        Assert.Equal(2, ownerBills.Count);
        Assert.Contains(ownerBills, b => b.BillType == BillType.Purchase && b.TotalAmount == 350);
        Assert.Contains(staffBills, b => b.BillType == BillType.Purchase && b.TotalAmount == 0);
    }

    [Fact]
    public void AllDesktopWindows_InstantiateWithoutXamlErrors()
    {
        Exception? uiError = null;
        Thread sta = new(() =>
        {
            try
            {
                if (System.Windows.Application.Current is null)
                {
                    App app = new();
                    app.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/PrathamNidhi.Desktop;component/Theme/ThemeTokens.xaml", UriKind.Absolute)
                    });
                }

                JsonAppTextService text = new("en");
                AppDbContext db = new(_dbPath, SmokeKey);
                AppUser owner = new() { FullName = "Smoke Owner", Role = UserRole.Owner, PinHash = "x" };

                _ = new MainWindow();
                _ = new AuthWorkspaceWindow(text);
                _ = new DailyEntryWindow(text, db, owner, _dbPath, _tempDir);
                _ = new ReportsWindow(text, db, owner, _tempDir);
                _ = new StaffManagementWindow(text, db);
                _ = new CustomerKhataWindow(text, db, owner);
                _ = new CustomerHistoryWindow(db, owner, "Rahul");
                _ = new ShopProfileWindow(text, _tempDir);
                _ = new OpeningBalanceWindow(text, db, owner, "2026-12-15");
                _ = new ReturnBillWindow(db, owner, CreateSampleBill("S-1", BillType.Sale, 500, owner.UserId), "2026-12-15");
            }
            catch (Exception ex) { uiError = ex; }
        });
        sta.SetApartmentState(ApartmentState.STA);
        sta.Start();
        sta.Join();
        Assert.Null(uiError);
    }

    private static async Task AssertAllTenTablesExistAsync(AppDbContext db)
    {
        string[] expected =
        [
            "AppUser", "UserDevice", "Customer", "Supplier", "Item",
            "ItemRateHistory", "Bill", "BillItem", "ActivityLog", "SyncQueue"
        ];
        await using SqliteConnection conn = await db.OpenConnectionAsync();
        foreach (string table in expected)
        {
            await using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name=$name;";
            cmd.Parameters.AddWithValue("$name", table);
            long count = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
            Assert.Equal(1L, count);
        }
    }

    private static Bill CreateSampleBill(string number, BillType type, double amount, string userId) => new()
    {
        BillNumber = number,
        BillType = type,
        PaymentMode = PaymentMode.Cash,
        TotalAmount = amount,
        CashAmount = amount,
        BillDateLocal = "2026-12-12",
        CreatedByUserId = userId,
        OriginDeviceId = "SMOKE-PC",
        Items = [new BillItem { ItemNameSpoken = "Chai", Quantity = 1, Unit = "pcs", UnitRate = amount, LineTotal = amount }]
    };

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDir))
        {
            try { Directory.Delete(_tempDir, recursive: true); } catch { /* ignore */ }
        }
    }
}
