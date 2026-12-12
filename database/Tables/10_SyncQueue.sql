-- 10. SyncQueue: Offline delta queue with deterministic ordering (LogicalClock + OriginDeviceId).
CREATE TABLE IF NOT EXISTS SyncQueue (
    QueueId         TEXT PRIMARY KEY,
    PayloadCipher   BLOB NOT NULL,
    LogicalClock    INTEGER NOT NULL,
    OriginDeviceId  TEXT NOT NULL,
    RetryCount      INTEGER NOT NULL DEFAULT 0,
    Status          TEXT NOT NULL CHECK (Status IN ('PENDING','SENT','ACKED','CONFLICT')),
    CreatedAtUtc    TEXT NOT NULL
);
