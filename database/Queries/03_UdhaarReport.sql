-- Query 4: Pending Customer Udhaar Recovery List (Ordered highest balance first)
SELECT CustomerId, Name, Phone, UdhaarBalance, UpdatedAtUtc
FROM Customer
WHERE IsActive = 1
  AND UdhaarBalance > 0
ORDER BY UdhaarBalance DESC;
