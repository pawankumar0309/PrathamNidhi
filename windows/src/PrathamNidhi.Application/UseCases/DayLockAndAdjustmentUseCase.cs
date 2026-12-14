using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Enforces 11:59 PM Auto-Midnight Day-Lock, Soft-Delete, and current-date Adjustments.</summary>
public sealed class DayLockAndAdjustmentUseCase(
    IDayLockRepository dayLockRepository,
    IBillRepository billRepository,
    IActivityLogRepository activityLog)
{
    public async Task<int> LockPastDaysAsync(
        string currentLocalDate,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        int lockedCount = await dayLockRepository.LockPastBillsAsync(currentLocalDate, cancellationToken);
        if (lockedCount > 0)
        {
            await LogEventAsync("DAY_LOCK", "Bill", currentLocalDate, $"{{\"locked\":{lockedCount}}}", actorUserId, deviceId, cancellationToken);
        }
        return lockedCount;
    }

    public async Task SoftDeleteTodayBillAsync(
        string billId,
        string currentLocalDate,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        Bill bill = await dayLockRepository.GetBillByIdAsync(billId, cancellationToken)
            ?? throw new InvalidOperationException("Bill not found.");
        if (bill.IsLocked || !string.Equals(bill.BillDateLocal, currentLocalDate, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Past-date or locked bill cannot be deleted. Use Adjustment.");
        }

        await dayLockRepository.SoftDeleteBillAsync(billId, cancellationToken);
        await LogEventAsync("SOFT_DELETE", "Bill", billId, "{}", actorUserId, deviceId, cancellationToken);
    }

    public async Task<string> CreateAdjustmentAsync(
        string originalBillId,
        double adjustmentAmount,
        string currentLocalDate,
        string actorUserId,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        Bill original = await dayLockRepository.GetBillByIdAsync(originalBillId, cancellationToken)
            ?? throw new InvalidOperationException("Original bill not found.");

        Bill adjustment = new()
        {
            BillNumber = $"ADJ-{original.BillNumber}",
            BillType = BillType.Adjustment,
            PaymentMode = original.PaymentMode,
            PartyId = original.PartyId,
            TotalAmount = adjustmentAmount,
            RefBillId = original.BillId,
            BillDateLocal = currentLocalDate,
            CreatedByUserId = actorUserId,
            OriginDeviceId = deviceId
        };
        await billRepository.SaveBillAsync(adjustment, cancellationToken);
        await LogEventAsync("ADJUST", "Bill", adjustment.BillId, $"{{\"refBillId\":\"{originalBillId}\"}}", actorUserId, deviceId, cancellationToken);
        return adjustment.BillId;
    }

    private Task LogEventAsync(string evt, string table, string id, string details, string user, string dev, CancellationToken ct) =>
        activityLog.AppendAsync(new ActivityLog
        {
            EventType = evt,
            EntityTable = table,
            EntityId = id,
            DetailsJson = details,
            ActorUserId = user,
            DeviceId = dev
        }, ct);
}
