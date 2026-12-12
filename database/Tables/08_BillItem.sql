-- 8. BillItem: Line items inside each Bill (UnitRate nullable for Purchase without item-wise rate).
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
