-- Query 5: Auto-Midnight Day-Lock (Freezes all bills strictly older than today)
UPDATE Bill
SET IsLocked = 1
WHERE BillDateLocal < $today
  AND IsLocked = 0;

-- Query 6: Soft-Delete a current-date unlocked Bill (never hard-delete)
UPDATE Bill
SET IsActive = 0
WHERE BillId = $billId
  AND IsLocked = 0;

-- Query 7: Latest ActivityLog timestamp (used for Clock Tampering detection)
SELECT MAX(EventAtUtc) AS LatestEventAtUtc
FROM ActivityLog;
