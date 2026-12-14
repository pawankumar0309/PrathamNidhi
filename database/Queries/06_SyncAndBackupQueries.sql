-- Query 10: Fetch pending SyncQueue packets in deterministic order (LogicalClock + OriginDeviceId)
SELECT QueueId, PayloadCipher, LogicalClock, OriginDeviceId, RetryCount, Status, CreatedAtUtc
FROM SyncQueue
WHERE Status = 'PENDING'
ORDER BY LogicalClock ASC, OriginDeviceId ASC;

-- Query 11: Mark SyncQueue packet acknowledged after E2EE P2P transfer
UPDATE SyncQueue
SET Status = 'ACKED'
WHERE QueueId = $queueId;
