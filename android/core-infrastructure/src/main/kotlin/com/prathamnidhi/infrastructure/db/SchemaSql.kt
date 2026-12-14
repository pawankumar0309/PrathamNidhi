package com.prathamnidhi.infrastructure.db

/**
 * 10-table SQLCipher `.hdbx` schema synced with `database/` and Windows `SchemaSql.cs`.
 */
object SchemaSql {
    val statements = listOf(
        """
        CREATE TABLE IF NOT EXISTS AppUsers (
            UserId INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Role TEXT NOT NULL DEFAULT 'OWNER',
            PinHash TEXT NOT NULL,
            FailedPinAttempts INTEGER NOT NULL DEFAULT 0,
            IsLocked INTEGER NOT NULL DEFAULT 0,
            IsActive INTEGER NOT NULL DEFAULT 1,
            CreatedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS Customers (
            CustomerId INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            PhoneNumber TEXT NOT NULL DEFAULT '',
            CurrentBalance REAL NOT NULL DEFAULT 0.0,
            IsActive INTEGER NOT NULL DEFAULT 1,
            UpdatedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS CatalogItems (
            ItemId INTEGER PRIMARY KEY AUTOINCREMENT,
            ItemName TEXT NOT NULL UNIQUE,
            DefaultPrice REAL NOT NULL DEFAULT 0.0,
            PurchaseRate REAL NOT NULL DEFAULT 0.0,
            IsActive INTEGER NOT NULL DEFAULT 1
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS ItemRateHistory (
            HistoryId INTEGER PRIMARY KEY AUTOINCREMENT,
            ItemId INTEGER NOT NULL,
            Price REAL NOT NULL,
            RecordedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS Bills (
            BillId INTEGER PRIMARY KEY AUTOINCREMENT,
            BillNumber TEXT NOT NULL,
            CustomerId INTEGER NULL,
            EntryType TEXT NOT NULL DEFAULT 'CASH_SALE',
            TotalAmount REAL NOT NULL,
            PaidAmount REAL NOT NULL DEFAULT 0.0,
            BusinessDate TEXT NOT NULL,
            RefBillId INTEGER NULL,
            Notes TEXT NOT NULL DEFAULT '',
            IsLocked INTEGER NOT NULL DEFAULT 0,
            IsActive INTEGER NOT NULL DEFAULT 1,
            CreatedByUserId INTEGER NOT NULL DEFAULT 1,
            CreatedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS BillItems (
            BillItemId INTEGER PRIMARY KEY AUTOINCREMENT,
            BillId INTEGER NOT NULL,
            ItemName TEXT NOT NULL,
            Quantity REAL NOT NULL,
            UnitPrice REAL NOT NULL,
            PurchaseRate REAL NOT NULL DEFAULT 0.0,
            LineTotal REAL NOT NULL
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS DayLocks (
            BusinessDate TEXT PRIMARY KEY,
            IsLocked INTEGER NOT NULL DEFAULT 0,
            LockedAtUtc TEXT NULL
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS ActivityLogs (
            LogId INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NULL,
            ActionCode TEXT NOT NULL,
            Details TEXT NOT NULL,
            CreatedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS SyncQueue (
            QueueId INTEGER PRIMARY KEY AUTOINCREMENT,
            EntityType TEXT NOT NULL,
            EntityId INTEGER NOT NULL,
            EncryptedPayload TEXT NOT NULL,
            Status TEXT NOT NULL DEFAULT 'PENDING',
            CreatedAtUtc TEXT NOT NULL DEFAULT (datetime('now'))
        );
        """.trimIndent(),
        """
        CREATE TABLE IF NOT EXISTS VaultMeta (
            MetaKey TEXT PRIMARY KEY,
            MetaValue TEXT NOT NULL
        );
        """.trimIndent()
    )
}
