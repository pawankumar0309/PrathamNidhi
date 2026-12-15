using Microsoft.Data.Sqlite;
using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Infrastructure.Database;
using PrathamNidhi.Infrastructure.Printing;
using PrathamNidhi.Infrastructure.Repositories;
using PrathamNidhi.Infrastructure.Security;
using PrathamNidhi.Utils.Security;
using PrathamNidhi.Utils.Text;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class EntryAndCashflowTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"prathamnidhi_6c_{Guid.NewGuid():N}");
    private readonly string _dbPath;
    private const string Key = "Phase6C-Test-Key-PrathamNidhi-2026!";

    public EntryAndCashflowTests()
    {
        Directory.CreateDirectory(_tempDir);
        _dbPath = Path.Combine(_tempDir, "phase6c.hdbx");
    }

    [Fact]
    public void ParseQuickEntry_ParsesSaleCreditAndPurchaseCorrectly()
    {
        ParsedEntryPreview creditSale = ParseQuickEntryUseCase.Parse("Rahul 500 chai udhaar");
        Assert.Equal(BillType.Sale, creditSale.EntryType);
        Assert.Equal(PaymentMode.Udhaar, creditSale.PaymentMode);
        Assert.Equal("Rahul", creditSale.PartyName);
        Assert.Equal(500, creditSale.TotalAmount);
        Assert.Equal("Chai", creditSale.ItemName);

        ParsedEntryPreview purchase = ParseQuickEntryUseCase.Parse("Kumar 3000 atta kharid");
        Assert.Equal(BillType.Purchase, purchase.EntryType);
        Assert.Equal(PaymentMode.Cash, purchase.PaymentMode);
        Assert.Equal(3000, purchase.TotalAmount);
    }

    [Fact]
    public async Task RecordEntry_UpdatesCashInHand_Credit_Profit_AndHidesFromStaff()
    {
        AppDbContext db = new(_dbPath, Key);
        InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
        InitDatabaseResult setup = await init.ExecuteAsync(_dbPath, Key, "Owner", PinHashHelper.HashPin("4829"), _tempDir, "en");

        RecordEntryUseCase record = new(
            new SaveBillUseCase(new SqlCipherBillRepository(db)),
            new SqlCipherCustomerRepository(db),
            new SqlCipherItemRepository(db),
            new SqlCipherActivityLogRepository(db));

        // 1. Cash Sale Rs 1000
        await record.ExecuteAsync(new RecordEntryRequest(
            BillType.Sale, PaymentMode.Cash, null, "Sugar", 10, "kg", 1000, "2026-12-14", setup.OwnerUserId, "WIN-01"));
        // 2. Credit (Udhaar) Sale Rs 500 to Rahul
        await record.ExecuteAsync(new RecordEntryRequest(
            BillType.Sale, PaymentMode.Udhaar, "Rahul", "Chai", 1, "pcs", 500, "2026-12-14", setup.OwnerUserId, "WIN-01"));
        // 3. Cash Purchase Rs 400 + Cash Expense Rs 100
        await record.ExecuteAsync(new RecordEntryRequest(
            BillType.Purchase, PaymentMode.Cash, "Kumar", "Atta", 10, "kg", 400, "2026-12-14", setup.OwnerUserId, "WIN-01"));
        await record.ExecuteAsync(new RecordEntryRequest(
            BillType.Expense, PaymentMode.Cash, null, "Tea", 1, "pcs", 100, "2026-12-14", setup.OwnerUserId, "WIN-01"));

        GetBusinessSummaryUseCase summaryUseCase = new(new SqlCipherSummaryRepository(db));
        BusinessSummary ownerSum = await summaryUseCase.ExecuteAsync("2026-12-14", "2026-12-14", UserRole.Owner);
        BusinessSummary staffSum = await summaryUseCase.ExecuteAsync("2026-12-14", "2026-12-14", UserRole.Staff);

        Assert.Equal(500, ownerSum.CashInHand);       // 1000 cash in - 400 - 100 = 500
        Assert.Equal(1500, ownerSum.TotalSales);      // 1000 + 500
        Assert.Equal(1000, ownerSum.NetProfit);       // 1500 - 400 - 100
        Assert.Equal(500, ownerSum.TotalReceivables); // Rahul udhaar
        Assert.Equal(0, staffSum.NetProfit);          // Hidden from Staff
        Assert.Equal(0, staffSum.TotalPurchases);     // Hidden from Staff
    }

    [Fact]
    public void ReceiptFormatter_ProducesThermalAndA4Html()
    {
        Bill bill = new()
        {
            BillNumber = "PN-101",
            BillType = BillType.Sale,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = 500,
            CashAmount = 500,
            BillDateLocal = "2026-12-14",
            CreatedByUserId = "U1",
            OriginDeviceId = "WIN-01",
            Items = [new BillItem { ItemNameSpoken = "Chai", Quantity = 2, Unit = "pcs", UnitRate = 250, LineTotal = 500 }]
        };
        ReceiptFormatter fmt = new();
        Assert.Contains("PN-101", fmt.FormatThermalReceipt(bill, "Ramesh Kirana"));
        Assert.Contains("<html>", fmt.FormatA4HtmlInvoice(bill, "Ramesh Kirana"));
    }

    [Fact]
    public void ParseQuickEntry_DetectsUpiHisabAndJama()
    {
        SmartAiCommand hisab = ParseQuickEntryUseCase.ParseSmartCommand("Rahul ka hisab");
        Assert.Equal(AiIntentKind.CustomerHisab, hisab.Intent);
        Assert.Equal("Rahul", hisab.Entry.PartyName);

        SmartAiCommand jama = ParseQuickEntryUseCase.ParseSmartCommand("Rahul ne 500 upi de diya");
        Assert.Equal(AiIntentKind.RecordJama, jama.Intent);
        Assert.Equal(PaymentMode.Upi, jama.Entry.PaymentMode);
        Assert.Equal(500, jama.Entry.TotalAmount);

        SmartAiCommand paidDefault = ParseQuickEntryUseCase.ParseSmartCommand("Rahul 300 chai");
        Assert.Equal(AiIntentKind.CreateEntry, paidDefault.Intent);
        Assert.Equal(PaymentMode.Cash, paidDefault.Entry.PaymentMode);

        Assert.Equal(AiIntentKind.OpenReports, ParseQuickEntryUseCase.ParseSmartCommand("Report do").Intent);
        Assert.Equal(AiIntentKind.OpenKhata, ParseQuickEntryUseCase.ParseSmartCommand("Khata dikhao").Intent);
    }

    [Fact]
    public void IndicTransliterator_ConvertsGujaratiToHindiAndEnglish()
    {
        Assert.Equal("मेहुल", IndicTransliterator.Transliterate("મેહુલ", "hi"));
        Assert.Equal("Mehul", IndicTransliterator.Transliterate("મેહુલ", "en"));

        SmartAiCommand gujaratiUdhaar = ParseQuickEntryUseCase.ParseSmartCommand("મેહુલ 500 બાકી");
        Assert.Equal(PaymentMode.Udhaar, gujaratiUdhaar.Entry.PaymentMode);
    }

    [Fact]
    public async Task MorningUdhaar_EveningJama_DoesNotDoubleCountSalesOrProfit()
    {
        const string key = "Test-PrathamNidhi-Key-2026!";
        AppDbContext db = new(_dbPath, key);
        InitDatabaseUseCase init = new(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService());
        InitDatabaseResult setup = await init.ExecuteAsync(_dbPath, key, "Pawan", PinHashHelper.HashPin("1234"), _tempDir, "en");

        RecordEntryUseCase record = new(new SaveBillUseCase(new SqlCipherBillRepository(db)),
            new SqlCipherCustomerRepository(db), new SqlCipherItemRepository(db), new SqlCipherActivityLogRepository(db));
        await record.ExecuteAsync(new RecordEntryRequest(BillType.Sale, PaymentMode.Udhaar, "Rahul", "Chai", 1, "pcs", 100, "2026-12-14", setup.OwnerUserId, "WIN-01"));

        Customer cust = await new SqlCipherCustomerRepository(db).GetOrCreateByNameAsync("Rahul");
        await new SqlCipherCustomerRepository(db).AddCreditAsync(cust.CustomerId, -100);
        await new SaveBillUseCase(new SqlCipherBillRepository(db)).ExecuteAsync(new Bill
        {
            BillNumber = "JAM-190000", BillType = BillType.MoneyIn, PaymentMode = PaymentMode.Cash,
            PartyId = cust.CustomerId, TotalAmount = 100, CashAmount = 100, UdhaarAmount = 0,
            BillDateLocal = "2026-12-14", CreatedByUserId = setup.OwnerUserId, OriginDeviceId = "WIN-01"
        });

        BusinessSummary sum = await new GetBusinessSummaryUseCase(new SqlCipherSummaryRepository(db)).ExecuteAsync("2026-12-14", "2026-12-14", UserRole.Owner);
        Assert.Equal(100, sum.CashInHand);
        Assert.Equal(100, sum.TotalSales);
        Assert.Equal(100, sum.NetProfit);
        Assert.Equal(0, sum.TotalReceivables);

        // Next day automatically carries forward Rs 100 as OpeningBalance
        BusinessSummary nextDay = await new GetBusinessSummaryUseCase(new SqlCipherSummaryRepository(db)).ExecuteAsync("2026-12-15", "2026-12-15", UserRole.Owner);
        Assert.Equal(100, nextDay.OpeningBalance);
        Assert.Equal(100, nextDay.CashInHand);
    }

    [Fact]
    public async Task QtyRateDiscount_And_PartialReturn_AdjustTotalsProperly()
    {
        ParsedEntryPreview rateEntry = ParseQuickEntryUseCase.Parse("100 chai 10 ke rate 100 discount");
        Assert.Equal(100, rateEntry.Quantity);
        Assert.Equal(10, rateEntry.UnitRate);
        Assert.Equal(100, rateEntry.DiscountAmount);
        Assert.Equal(900, rateEntry.TotalAmount);

        const string key = "Test-PrathamNidhi-Key-2026!";
        AppDbContext db = new(_dbPath, key);
        InitDatabaseResult setup = await new InitDatabaseUseCase(new SqlCipherDbInitializer(), new SqlCipherUserRepository(db), new RecoveryKeyService())
            .ExecuteAsync(_dbPath, key, "Pawan", PinHashHelper.HashPin("1234"), _tempDir, "en");
        SaveBillUseCase save = new(new SqlCipherBillRepository(db));
        await save.ExecuteAsync(new Bill
        {
            BillNumber = "S-500", BillType = BillType.Sale, PaymentMode = PaymentMode.Cash,
            TotalAmount = 500, CashAmount = 500, BillDateLocal = "2026-12-15", CreatedByUserId = setup.OwnerUserId, OriginDeviceId = "WIN-01"
        });
        await save.ExecuteAsync(new Bill
        {
            BillNumber = "RET-200", BillType = BillType.Adjustment, PaymentMode = PaymentMode.Cash,
            TotalAmount = 200, CashAmount = 200, BillDateLocal = "2026-12-15", CreatedByUserId = setup.OwnerUserId, OriginDeviceId = "WIN-01"
        });
        BusinessSummary sum = await new GetBusinessSummaryUseCase(new SqlCipherSummaryRepository(db)).ExecuteAsync("2026-12-15", "2026-12-15", UserRole.Owner);
        Assert.Equal(300, sum.CashInHand);
        Assert.Equal(300, sum.TotalSales);
        Assert.Equal(300, sum.NetProfit);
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
