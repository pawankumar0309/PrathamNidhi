-- 1. AppUser: Owner and Staff accounts, PBKDF2 PIN hash, role, and preferred UI language.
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
