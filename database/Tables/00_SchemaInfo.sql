-- Tracks database schema version so future upgrades run safely without losing data.
CREATE TABLE IF NOT EXISTS SchemaInfo (
    Version      INTEGER PRIMARY KEY,
    AppliedAtUtc TEXT NOT NULL
);
