-- Query 8: Auto-learn item lookup and last-10 rate history retention
SELECT ItemId, CanonicalName, AliasesJson, DefaultUnit, LastSaleRate
FROM Item
WHERE LOWER(CanonicalName) = LOWER($name) AND IsActive = 1
LIMIT 1;

-- Query 9: Role-isolated daily cashflow & profit summary
SELECT
  COALESCE(SUM(CASE WHEN BillType IN ('SALE','GALLA_IN') THEN CashAmount ELSE 0 END), 0)
  - COALESCE(SUM(CASE WHEN BillType IN ('PURCHASE','EXPENSE','GALLA_OUT') THEN CashAmount ELSE 0 END), 0) AS CashInHand,
  COALESCE(SUM(CASE WHEN BillType = 'SALE' THEN TotalAmount ELSE 0 END), 0) AS TotalSales,
  COALESCE(SUM(CASE WHEN BillType = 'PURCHASE' THEN TotalAmount ELSE 0 END), 0) AS TotalPurchases,
  COALESCE(SUM(CASE WHEN BillType = 'EXPENSE' THEN TotalAmount ELSE 0 END), 0) AS TotalExpenses
FROM Bill
WHERE IsActive = 1 AND BillDateLocal BETWEEN $fromDate AND $toDate;
