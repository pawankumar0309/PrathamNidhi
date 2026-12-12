using PrathamNidhi.Application.UseCases;
using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;
using Xunit;

namespace PrathamNidhi.Tests;

public sealed class InputValidationTests
{
    private sealed class NoOpBillRepository : IBillRepository
    {
        public Task SaveBillAsync(Bill bill, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<Bill>> GetBillsByDateAsync(string d, bool r, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<Bill>>([]);
    }

    [Theory]
    [InlineData("", "2026-12-12", 100)]
    [InlineData("B-01", "12-12-2026", 100)]
    [InlineData("B-01", "2026-12-12", -50)]
    public async Task SaveBill_RejectsInvalidBillInput(string billNumber, string date, double total)
    {
        SaveBillUseCase useCase = new(new NoOpBillRepository());
        Bill badBill = new()
        {
            BillNumber = billNumber,
            BillType = BillType.Sale,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = total,
            BillDateLocal = date,
            CreatedByUserId = "U1",
            OriginDeviceId = "WIN-01"
        };

        await Assert.ThrowsAnyAsync<ArgumentException>(() => useCase.ExecuteAsync(badBill));
    }

    [Theory]
    [InlineData("", 1, 100)]
    [InlineData("Chai", 0, 100)]
    [InlineData("Chai", -2, 100)]
    [InlineData("Chai", 1, -10)]
    public async Task SaveBill_RejectsInvalidLineItem(string itemName, double qty, double total)
    {
        SaveBillUseCase useCase = new(new NoOpBillRepository());
        Bill bill = new()
        {
            BillNumber = "B-02",
            BillType = BillType.Sale,
            PaymentMode = PaymentMode.Cash,
            TotalAmount = 100,
            BillDateLocal = "2026-12-12",
            CreatedByUserId = "U1",
            OriginDeviceId = "WIN-01",
            Items = [new BillItem { ItemNameSpoken = itemName, Quantity = qty, LineTotal = total }]
        };

        await Assert.ThrowsAnyAsync<ArgumentException>(() => useCase.ExecuteAsync(bill));
    }
}
