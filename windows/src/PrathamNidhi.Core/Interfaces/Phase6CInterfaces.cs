using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Core.Interfaces;

/// <summary>Customer credit (receivables) persistence contract.</summary>
public interface ICustomerRepository
{
    Task<Customer> GetOrCreateByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddCreditAsync(string customerId, double deltaAmount, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetReceivablesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Auto-learned item catalog and last-10 rate history contract.</summary>
public interface IItemRepository
{
    Task<CatalogItem> GetOrLearnItemAsync(string spokenName, string unit, double? saleRate, CancellationToken cancellationToken = default);
    Task RecordRateAsync(string itemId, BillType billType, double rate, CancellationToken cancellationToken = default);
}

/// <summary>CashInHand, NetProfit, and Receivables summary queries.</summary>
public interface ISummaryRepository
{
    Task<BusinessSummary> GetSummaryAsync(string fromDate, string toDate, bool includePurchaseAndProfit, CancellationToken cancellationToken = default);
}

/// <summary>On-demand receipt formatter (58mm/80mm thermal text + A4 HTML).</summary>
public interface IReceiptFormatter
{
    string FormatThermalReceipt(Bill bill, string businessName);
    string FormatA4HtmlInvoice(Bill bill, string businessName);
}
