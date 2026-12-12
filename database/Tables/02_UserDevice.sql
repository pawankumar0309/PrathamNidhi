-- 2. UserDevice: Paired Android and Windows devices with X25519 public key for E2EE P2P sync.
CREATE TABLE IF NOT EXISTS UserDevice (
    DeviceId        TEXT PRIMARY KEY,
    UserId          TEXT NOT NULL REFERENCES AppUser(UserId),
    DeviceName      TEXT NOT NULL,
    Platform        TEXT NOT NULL CHECK (Platform IN ('ANDROID', 'WINDOWS')),
    PublicKeyX25519 TEXT NOT NULL,
    IsApproved      INTEGER NOT NULL DEFAULT 0,
    LastSyncUtc     TEXT,
    DeviceAdminOn   INTEGER NOT NULL DEFAULT 0
);
