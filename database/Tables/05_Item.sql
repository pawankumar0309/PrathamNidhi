-- 5. Item: Smart auto-learned item/service names and regional aliases (no fixed price lock).
CREATE TABLE IF NOT EXISTS Item (
    ItemId          TEXT PRIMARY KEY,
    CanonicalName   TEXT NOT NULL,
    AliasesJson     TEXT NOT NULL DEFAULT '[]',
    DefaultUnit     TEXT NOT NULL DEFAULT 'pcs',
    LastSaleRate    REAL,
    IsActive        INTEGER NOT NULL DEFAULT 1
);
