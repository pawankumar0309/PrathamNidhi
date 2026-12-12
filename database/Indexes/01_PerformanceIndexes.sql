-- Sub-second reporting indexes across 5-10 years of Bill and SyncQueue data.
CREATE INDEX IF NOT EXISTS idx_bill_date_active ON Bill(BillDateLocal, IsActive, BillType);
CREATE INDEX IF NOT EXISTS idx_bill_party ON Bill(PartyId, BillDateLocal);
CREATE INDEX IF NOT EXISTS idx_sync_pending ON SyncQueue(Status, LogicalClock, OriginDeviceId);
