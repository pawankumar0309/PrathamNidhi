using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Core.Entities;

/// <summary>Live business cashflow and profit summary.</summary>
public sealed record BusinessSummary(
    double CashInHand,
    double TotalSales,
    double TotalPurchases,
    double TotalExpenses,
    double NetProfit,
    double TotalReceivables,
    double OnlineUpiTotal = 0,
    double OpeningBalance = 0);

/// <summary>Learned item master entry.</summary>
public sealed class CatalogItem
{
    public string ItemId { get; init; } = Guid.NewGuid().ToString("N");
    public required string CanonicalName { get; init; }
    public string AliasesJson { get; init; } = "[]";
    public string DefaultUnit { get; init; } = "pcs";
    public double? LastSaleRate { get; set; }
}

/// <summary>Parsed quick-entry preview from voice or text command.</summary>
public sealed record ParsedEntryPreview(
    BillType EntryType,
    PaymentMode PaymentMode,
    string? PartyName,
    string ItemName,
    double Quantity,
    string Unit,
    double TotalAmount,
    double UnitRate = 0,
    double DiscountAmount = 0);

/// <summary>Intent recognized by the offline Smart AI assistant.</summary>
public enum AiIntentKind
{
    CreateEntry,
    CustomerHisab,
    RecordJama,
    OpenReports,
    OpenKhata,
    PrintLastBill,
    DeleteLastBill,
    RecordReturn
}

/// <summary>Structured command returned by Smart AI parser.</summary>
public sealed record SmartAiCommand(AiIntentKind Intent, ParsedEntryPreview Entry);
