using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Core.Entities;

/// <summary>Owner or staff account stored in AppUser.</summary>
public sealed class AppUser
{
    public string UserId { get; init; } = Guid.NewGuid().ToString("N");
    public required string FullName { get; init; }
    public required UserRole Role { get; init; }
    public required string PinHash { get; init; }
    public string PreferredLocale { get; init; } = "en";
    public bool IsActive { get; init; } = true;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}

/// <summary>Customer credit (Udhaar) record.</summary>
public sealed class Customer
{
    public string CustomerId { get; init; } = Guid.NewGuid().ToString("N");
    public required string Name { get; init; }
    public string? Phone { get; init; }
    public double UdhaarBalance { get; set; }
    public bool IsActive { get; init; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Universal business bill (Sale, Purchase, Expense, Galla, Adjustment).</summary>
public sealed class Bill
{
    public string BillId { get; init; } = Guid.NewGuid().ToString("N");
    public required string BillNumber { get; init; }
    public required BillType BillType { get; init; }
    public required PaymentMode PaymentMode { get; init; }
    public string? PartyId { get; init; }
    public double TotalAmount { get; init; }
    public double CashAmount { get; init; }
    public double UdhaarAmount { get; init; }
    public string? RefBillId { get; init; }
    public required string BillDateLocal { get; init; }
    public bool IsLocked { get; init; }
    public bool IsActive { get; init; } = true;
    public required string CreatedByUserId { get; init; }
    public required string OriginDeviceId { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public string? PartyName { get; set; }
    public double DiscountAmount { get; set; }
    public List<BillItem> Items { get; init; } = [];
}

/// <summary>Line item belonging to a Bill.</summary>
public sealed class BillItem
{
    public string LineId { get; init; } = Guid.NewGuid().ToString("N");
    public string BillId { get; set; } = string.Empty;
    public string? ItemId { get; init; }
    public required string ItemNameSpoken { get; init; }
    public double Quantity { get; init; } = 1.0;
    public string Unit { get; init; } = "pcs";
    public double? UnitRate { get; init; }
    public double LineTotal { get; init; }
}
