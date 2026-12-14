using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Records a 3-in-1 business entry, updates Customer credit, and auto-learns Item &amp; RateHistory.</summary>
public sealed class RecordEntryUseCase(
    SaveBillUseCase saveBillUseCase,
    ICustomerRepository customerRepository,
    IItemRepository itemRepository,
    IActivityLogRepository activityLog)
{
    public async Task<string> ExecuteAsync(
        RecordEntryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.TotalAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Amount must be greater than zero.");
        }

        string? partyId = await ResolveCustomerCreditAsync(request, cancellationToken);
        CatalogItem learned = await LearnItemAsync(request, cancellationToken);
        Bill bill = BuildBill(request, partyId, learned.ItemId);

        string billId = await saveBillUseCase.ExecuteAsync(bill, cancellationToken);
        await LogCreateAsync(bill, cancellationToken);
        return billId;
    }

    private async Task<string?> ResolveCustomerCreditAsync(RecordEntryRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.PartyName))
        {
            return null;
        }
        Customer customer = await customerRepository.GetOrCreateByNameAsync(req.PartyName.Trim(), ct);
        if (req.EntryType == BillType.Sale && req.PaymentMode == PaymentMode.Udhaar)
        {
            await customerRepository.AddCreditAsync(customer.CustomerId, req.TotalAmount, ct);
        }
        return customer.CustomerId;
    }

    private async Task<CatalogItem> LearnItemAsync(RecordEntryRequest req, CancellationToken ct)
    {
        double? rate = req.Quantity > 0 ? Math.Round(req.TotalAmount / req.Quantity, 2) : null;
        CatalogItem item = await itemRepository.GetOrLearnItemAsync(
            req.ItemName.Trim(), req.Unit, req.EntryType == BillType.Sale ? rate : null, ct);
        if (rate is > 0 && req.EntryType is BillType.Sale or BillType.Purchase)
        {
            await itemRepository.RecordRateAsync(item.ItemId, req.EntryType, rate.Value, ct);
        }
        return item;
    }

    private static Bill BuildBill(RecordEntryRequest req, string? partyId, string itemId)
    {
        bool isPaid = req.PaymentMode is PaymentMode.Cash or PaymentMode.Upi;
        return new Bill
        {
            BillNumber = $"PN-{DateTime.Now:HHmmss}",
            BillType = req.EntryType,
            PaymentMode = req.PaymentMode,
            PartyId = partyId,
            TotalAmount = req.TotalAmount,
            CashAmount = isPaid ? req.TotalAmount : 0,
            UdhaarAmount = isPaid ? 0 : req.TotalAmount,
            BillDateLocal = req.EntryDateLocal,
            CreatedByUserId = req.UserId,
            OriginDeviceId = req.DeviceId,
            Items =
            [
                new BillItem
                {
                    ItemId = itemId,
                    ItemNameSpoken = req.ItemName.Trim(),
                    Quantity = req.Quantity,
                    Unit = req.Unit,
                    UnitRate = req.Quantity > 0 ? Math.Round(req.TotalAmount / req.Quantity, 2) : null,
                    LineTotal = req.TotalAmount
                }
            ]
        };
    }

    private Task LogCreateAsync(Bill bill, CancellationToken ct) =>
        activityLog.AppendAsync(new ActivityLog
        {
            EventType = "CREATE",
            EntityTable = "Bill",
            EntityId = bill.BillId,
            DetailsJson = $"{{\"type\":\"{bill.BillType}\",\"total\":{bill.TotalAmount}}}",
            ActorUserId = bill.CreatedByUserId,
            DeviceId = bill.OriginDeviceId
        }, ct);
}

public sealed record RecordEntryRequest(
    BillType EntryType,
    PaymentMode PaymentMode,
    string? PartyName,
    string ItemName,
    double Quantity,
    string Unit,
    double TotalAmount,
    string EntryDateLocal,
    string UserId,
    string DeviceId);
