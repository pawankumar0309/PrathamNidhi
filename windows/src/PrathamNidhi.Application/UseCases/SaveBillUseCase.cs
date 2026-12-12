using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Validates and saves a 3-in-1 Bill and its BillItems.</summary>
public sealed class SaveBillUseCase(IBillRepository billRepository)
{
    public async Task<string> ExecuteAsync(Bill bill, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bill);
        if (bill.TotalAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bill), "Bill total cannot be negative.");
        }

        foreach (BillItem item in bill.Items)
        {
            item.BillId = bill.BillId;
        }

        await billRepository.SaveBillAsync(bill, cancellationToken);
        return bill.BillId;
    }
}
