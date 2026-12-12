-- 3. Customer: Customer profile and live UdhaarBalance (credit).
CREATE TABLE IF NOT EXISTS Customer (
    CustomerId      TEXT PRIMARY KEY,
    Name            TEXT NOT NULL,
    Phone           TEXT,
    UdhaarBalance   REAL NOT NULL DEFAULT 0.0,
    IsActive        INTEGER NOT NULL DEFAULT 1,
    UpdatedAtUtc    TEXT NOT NULL
);
