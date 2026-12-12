-- Query 1: Fetch active bills for a local date (Used by SqlCipherBillRepository.GetBillsByDateAsync)
-- Note: For STAFF role, application layer hides TotalAmount/CashAmount/UdhaarAmount on PURCHASE bills.
SELECT BillId, BillNumber, BillType, PaymentMode, PartyId,
       TotalAmount, CashAmount, UdhaarAmount, RefBillId,
       BillDateLocal, IsLocked, IsActive, CreatedByUserId,
       OriginDeviceId, CreatedAtUtc
FROM Bill
WHERE BillDateLocal = $date
  AND IsActive = 1
ORDER BY CreatedAtUtc DESC;

-- Query 2: Fetch line items for a specific Bill
SELECT LineId, BillId, ItemId, ItemNameSpoken, Quantity, Unit, UnitRate, LineTotal
FROM BillItem
WHERE BillId = $billId;
