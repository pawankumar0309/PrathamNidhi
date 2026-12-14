using PrathamNidhi.Core.Entities;
using PrathamNidhi.Core.Enums;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Application.UseCases;

/// <summary>Validates 4-8 digit PIN, enforces 5-attempt lockout, and supports Recovery_Key unlock.</summary>
public sealed class OwnerLoginUseCase(
    IAuthRepository authRepository,
    IActivityLogRepository activityLog)
{
    public const int MaxFailedAttempts = 5;
    private int _failedAttempts;

    public bool IsLockedOut => _failedAttempts >= MaxFailedAttempts;

    public static bool IsValidPinFormat(string? pin) =>
        !string.IsNullOrWhiteSpace(pin) && pin.Length is >= 4 and <= 8 && pin.All(char.IsDigit);

    public async Task<LoginResult> LoginAsync(
        string pin,
        string deviceId,
        CancellationToken cancellationToken = default)
    {
        if (IsLockedOut)
        {
            return new LoginResult(false, AppErrorCode.PinFailed, null);
        }
        if (!IsValidPinFormat(pin))
        {
            return await RecordFailureAsync("INVALID_FORMAT", deviceId, cancellationToken);
        }

        AppUser? owner = await authRepository.GetPrimaryOwnerAsync(cancellationToken);
        if (owner is null || !await authRepository.VerifyPinAsync(pin, owner.PinHash))
        {
            return await RecordFailureAsync("WRONG_PIN", deviceId, cancellationToken);
        }

        _failedAttempts = 0;
        return new LoginResult(true, AppErrorCode.None, owner);
    }

    public bool TryUnlockWithRecoveryPhrase(string? enteredPhrase, string expectedPhrase)
    {
        if (string.IsNullOrWhiteSpace(enteredPhrase) || string.IsNullOrWhiteSpace(expectedPhrase))
        {
            return false;
        }
        if (!string.Equals(enteredPhrase.Trim(), expectedPhrase.Trim(), StringComparison.Ordinal))
        {
            return false;
        }

        _failedAttempts = 0;
        return true;
    }

    private async Task<LoginResult> RecordFailureAsync(string reason, string deviceId, CancellationToken ct)
    {
        _failedAttempts++;
        await activityLog.AppendAsync(new ActivityLog
        {
            EventType = "PIN_FAILED",
            EntityTable = "AppUser",
            EntityId = "OWNER",
            DetailsJson = $"{{\"reason\":\"{reason}\",\"attempts\":{_failedAttempts}}}",
            ActorUserId = "OWNER",
            DeviceId = deviceId
        }, ct);
        return new LoginResult(false, AppErrorCode.PinFailed, null);
    }
}

public sealed record LoginResult(bool Success, AppErrorCode ErrorCode, AppUser? User);
