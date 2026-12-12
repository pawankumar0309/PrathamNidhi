-- 4. Supplier: Supplier profile and payable balance (purchase info hidden from Staff).
CREATE TABLE IF NOT EXISTS Supplier (
    SupplierId      TEXT PRIMARY KEY,
    Name            TEXT NOT NULL,
    Phone           TEXT,
    PayableBalance  REAL NOT NULL DEFAULT 0.0,
    IsActive        INTEGER NOT NULL DEFAULT 1,
    UpdatedAtUtc    TEXT NOT NULL
);
