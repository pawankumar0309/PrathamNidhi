-- 6. ItemRateHistory: Stores last 10 dynamic Sale/Purchase rates per item for auto-complete.
CREATE TABLE IF NOT EXISTS ItemRateHistory (
    RateId          TEXT PRIMARY KEY,
    ItemId          TEXT NOT NULL REFERENCES Item(ItemId),
    BillType        TEXT NOT NULL CHECK (BillType IN ('SALE', 'PURCHASE')),
    Rate            REAL NOT NULL,
    RecordedAtUtc   TEXT NOT NULL
);
