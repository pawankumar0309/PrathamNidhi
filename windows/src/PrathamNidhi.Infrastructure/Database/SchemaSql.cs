namespace PrathamNidhi.Infrastructure.Database;

/// <summary>10-Table .hdbx DDL + SchemaVersion for future-proof upgrades.</summary>
internal static class SchemaSql
{
    internal const string CreateAllTablesSql = """
        PRAGMA foreign_keys = ON;
        PRAGMA journal_mode = WAL;

        CREATE TABLE IF NOT EXISTS SchemaInfo (
            Version INTEGER PRIMARY KEY,
            AppliedAtUtc TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS AppUser (
            UserId          TEXT PRIMARY KEY,
            FullName        TEXT NOT NULL,
            Role            TEXT NOT NULL CHECK (Role IN ('OWNER', 'STAFF')),
            PinHash         TEXT NOT NULL,
            VoiceprintBlob  BLOB,
            PreferredLocale TEXT NOT NULL DEFAULT 'en',
            IsActive        INTEGER NOT NULL DEFAULT 1,
            CreatedAtUtc    TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS UserDevice (
            DeviceId        TEXT PRIMARY KEY,
            UserId          TEXT NOT NULL REFERENCES AppUser(UserId),
            DeviceName      TEXT NOT NULL,
            Platform        TEXT NOT NULL CHECK (Platform IN ('ANDROID', 'WINDOWS')),
            PublicKeyX25519 TEXT NOT NULL,
            IsApproved      INTEGER NOT NULL DEFAULT 0,
            LastSyncUtc     TEXT,
            DeviceAdminOn   INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS Customer (
            CustomerId      TEXT PRIMARY KEY,
            Name            TEXT NOT NULL,
            Phone           TEXT,
            UdhaarBalance   REAL NOT NULL DEFAULT 0.0,
            IsActive        INTEGER NOT NULL DEFAULT 1,
            UpdatedAtUtc    TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Supplier (
            SupplierId      TEXT PRIMARY KEY,
            Name            TEXT NOT NULL,
            Phone           TEXT,
            PayableBalance  REAL NOT NULL DEFAULT 0.0,
            IsActive        INTEGER NOT NULL DEFAULT 1,
            UpdatedAtUtc    TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Item (
            ItemId          TEXT PRIMARY KEY,
            CanonicalName   TEXT NOT NULL,
            AliasesJson     TEXT NOT NULL DEFAULT '[]',
            DefaultUnit     TEXT NOT NULL DEFAULT 'pcs',
            LastSaleRate    REAL,
            IsActive        INTEGER NOT NULL DEFAULT 1
        );

        CREATE TABLE IF NOT EXISTS ItemRateHistory (
            RateId          TEXT PRIMARY KEY,
            ItemId          TEXT NOT NULL REFERENCES Item(ItemId),
            BillType        TEXT NOT NULL CHECK (BillType IN ('SALE', 'PURCHASE')),
            Rate            REAL NOT NULL,
            RecordedAtUtc   TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Bill (
            BillId          TEXT PRIMARY KEY,
            BillNumber      TEXT NOT NULL,
            BillType        TEXT NOT NULL CHECK (BillType IN ('SALE','PURCHASE','EXPENSE','MONEY_IN','MONEY_OUT','GALLA_IN','GALLA_OUT','ADJUSTMENT')),
            PaymentMode     TEXT NOT NULL CHECK (PaymentMode IN ('CASH','UDHAAR','MIXED')),
            PartyId         TEXT,
            TotalAmount     REAL NOT NULL,
            CashAmount      REAL NOT NULL DEFAULT 0.0,
            UdhaarAmount    REAL NOT NULL DEFAULT 0.0,
            RefBillId       TEXT,
            BillDateLocal   TEXT NOT NULL,
            IsLocked        INTEGER NOT NULL DEFAULT 0,
            IsActive        INTEGER NOT NULL DEFAULT 1,
            CreatedByUserId TEXT NOT NULL REFERENCES AppUser(UserId),
            OriginDeviceId  TEXT NOT NULL,
            CreatedAtUtc    TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS BillItem (
            LineId          TEXT PRIMARY KEY,
            BillId          TEXT NOT NULL REFERENCES Bill(BillId),
            ItemId          TEXT REFERENCES Item(ItemId),
            ItemNameSpoken  TEXT NOT NULL,
            Quantity        REAL NOT NULL DEFAULT 1.0,
            Unit            TEXT NOT NULL DEFAULT 'pcs',
            UnitRate        REAL,
            LineTotal       REAL NOT NULL
        );

        CREATE TABLE IF NOT EXISTS ActivityLog (
            ActivityId      TEXT PRIMARY KEY,
            EventType       TEXT NOT NULL,
            EntityTable     TEXT NOT NULL,
            EntityId        TEXT NOT NULL,
            DetailsJson     TEXT NOT NULL,
            ActorUserId     TEXT NOT NULL,
            DeviceId        TEXT NOT NULL,
            EventAtUtc      TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS SyncQueue (
            QueueId         TEXT PRIMARY KEY,
            PayloadCipher   BLOB NOT NULL,
            LogicalClock    INTEGER NOT NULL,
            OriginDeviceId  TEXT NOT NULL,
            RetryCount      INTEGER NOT NULL DEFAULT 0,
            Status          TEXT NOT NULL CHECK (Status IN ('PENDING','SENT','ACKED','CONFLICT')),
            CreatedAtUtc    TEXT NOT NULL
        );

        CREATE INDEX IF NOT EXISTS idx_bill_date_active ON Bill(BillDateLocal, IsActive, BillType);
        CREATE INDEX IF NOT EXISTS idx_bill_party ON Bill(PartyId, BillDateLocal);
        CREATE INDEX IF NOT EXISTS idx_sync_pending ON SyncQueue(Status, LogicalClock, OriginDeviceId);

        INSERT OR IGNORE INTO SchemaInfo(Version, AppliedAtUtc) VALUES (1, datetime('now'));
        PRAGMA wal_checkpoint(TRUNCATE);
        """;
}
