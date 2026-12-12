-- Query 3: Live Galla (Cash-in-Hand) & Net Profit Summary (Owner Only)
SELECT
    COALESCE(SUM(CASE WHEN BillType IN ('SALE', 'GALLA_IN') THEN CashAmount ELSE 0 END), 0)
  - COALESCE(SUM(CASE WHEN BillType IN ('PURCHASE', 'EXPENSE', 'GALLA_OUT') THEN CashAmount ELSE 0 END), 0) AS LiveGallaCash,
    COALESCE(SUM(CASE WHEN BillType = 'SALE' THEN TotalAmount ELSE 0 END), 0)
  - COALESCE(SUM(CASE WHEN BillType IN ('PURCHASE', 'EXPENSE') THEN TotalAmount ELSE 0 END), 0) AS NetProfit
FROM Bill
WHERE IsActive = 1
  AND BillDateLocal BETWEEN $fromDate AND $toDate;
