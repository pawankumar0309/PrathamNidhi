using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;

namespace PrathamNidhi.Core.Interfaces;

/// <summary>Append-only ActivityLog persistence and latest timestamp lookup.</summary>
public interface IActivityLogRepository
{
    Task AppendAsync(ActivityLog entry, CancellationToken cancellationToken = default);
    Task<DateTime?> GetLatestEventUtcAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActivityLog>> GetRecentAsync(int limit = 20, CancellationToken cancellationToken = default);
}

/// <summary>Day-lock, soft-delete, and bill lookup contract for Phase 6B.</summary>
public interface IDayLockRepository
{
    Task<int> LockPastBillsAsync(string currentLocalDate, CancellationToken cancellationToken = default);
    Task<Bill?> GetBillByIdAsync(string billId, CancellationToken cancellationToken = default);
    Task SoftDeleteBillAsync(string billId, CancellationToken cancellationToken = default);
}

/// <summary>Auth helper for Owner/Staff PIN lookup and verification.</summary>
public interface IAuthRepository
{
    Task<AppUser?> GetPrimaryOwnerAsync(CancellationToken cancellationToken = default);
    Task<bool> VerifyPinAsync(string plainPin, string storedHash);
}
