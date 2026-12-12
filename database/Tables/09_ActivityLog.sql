-- 9. ActivityLog: Append-only immutable audit trail (Create, Soft-Delete, Day-Lock, USB Import).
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
