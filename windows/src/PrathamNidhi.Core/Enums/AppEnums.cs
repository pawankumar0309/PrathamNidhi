namespace PrathamNidhi.Core.Enums;

/// <summary>Role of a user inside PrathamNidhi.</summary>
public enum UserRole
{
    Owner,
    Staff
}

/// <summary>Supported 3-in-1 + Galla + Adjustment bill types.</summary>
public enum BillType
{
    Sale,
    Purchase,
    Expense,
    MoneyIn,
    MoneyOut,
    Adjustment
}

/// <summary>Payment mode for a bill.</summary>
public enum PaymentMode
{
    Cash,
    Udhaar,
    Mixed,
    Upi
}

/// <summary>Seven unified offline-friendly error states (BR-31).</summary>
public enum AppErrorCode
{
    None,
    NoConnectivity,
    SyncFailed,
    ConflictDetected,
    VaultLocked,
    PinFailed,
    ClockTampering,
    BackupPending
}

/// <summary>Isolated runtime environments so DEV/TEST/STAGING never touch PROD data.</summary>
public enum AppEnvironment
{
    Development,
    Testing,
    Staging,
    Production
}
