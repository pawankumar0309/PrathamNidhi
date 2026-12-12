-- 7. Bill: 3-in-1 universal entry (Sale, Purchase, Expense, Galla In/Out, Adjustment).
CREATE TABLE IF NOT EXISTS Bill (
    BillId          TEXT PRIMARY KEY,
    BillNumber      TEXT NOT NULL,
    BillType        TEXT NOT NULL CHECK (BillType IN ('SALE','PURCHASE','EXPENSE','GALLA_IN','GALLA_OUT','ADJUSTMENT')),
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
