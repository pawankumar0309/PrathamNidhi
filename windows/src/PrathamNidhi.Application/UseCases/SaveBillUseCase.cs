using System.Globalization;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Validates input data and saves a 3-in-1 Bill and its BillItems.</summary>
public sealed class SaveBillUseCase(IBillRepository billRepository)
{
    public async Task<string> ExecuteAsync(Bill bill, CancellationToken cancellationToken = default)
    {
        ValidateBill(bill);
        foreach (BillItem item in bill.Items)
        {
            ValidateBillItem(item);
            item.BillId = bill.BillId;
        }

        await billRepository.SaveBillAsync(bill, cancellationToken);
        return bill.BillId;
    }

    private static void ValidateBill(Bill bill)
    {
        ArgumentNullException.ThrowIfNull(bill);
        ArgumentException.ThrowIfNullOrWhiteSpace(bill.BillNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(bill.CreatedByUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(bill.OriginDeviceId);

        if (!DateOnly.TryParseExact(bill.BillDateLocal, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            throw new ArgumentException("BillDateLocal must use yyyy-MM-dd format.", nameof(bill));
        }
        if (bill.TotalAmount < 0 || bill.CashAmount < 0 || bill.UdhaarAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bill), "Bill amounts cannot be negative.");
        }
    }

    private static void ValidateBillItem(BillItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentException.ThrowIfNullOrWhiteSpace(item.ItemNameSpoken);
        if (item.Quantity <= 0 || item.LineTotal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(item), "Item quantity must be > 0 and total >= 0.");
        }
    }
}
