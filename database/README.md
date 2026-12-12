# PrathamNidhi Database Project (`prathamnidhi.hdbx`)

## English Overview
This folder documents the complete **SQLCipher (AES-256)** database schema, indexes, and queries used inside `prathamnidhi.hdbx`.
- **Total Tables:** `10` core business tables (`AppUser` → `SyncQueue`) + `1` `SchemaInfo` version table.
- **No `Stock` Table in v1.0:** By design, v1.0 stores clean `Bill` and `BillItem` records without strict stock-blocking.
- **Future-Proof:** Code in `PrathamNidhi.Core` / `PrathamNidhi.Application` depends only on interfaces, so changing the DB engine only touches `PrathamNidhi.Infrastructure`.
- **4-Environment Isolation (`AppEnvironmentPaths`):** `Development` (`dev/`), `Testing` (`%Temp%`), `Staging` (`staging/` for UAT), and `Production` (`prod/` for real users) always use separate `.hdbx` files.

## Hinglish Overview (Aasaan Bhasha Mein)
Is folder mein `prathamnidhi.hdbx` database ke saare **10 tables**, **indexes**, aur **queries** ek jagah rakhe gaye hain taaki koi bhi developer dekh kar samajh sake ki kaunse table mein kya data hai aur kaunsi query chal rahi hai.

| # | File | Table Name | Kya Data Store Hota Hai (What It Stores) |
| :--- | :--- | :--- | :--- |
| 0 | `Tables/00_SchemaInfo.sql` | `SchemaInfo` | Database schema version (`1`) for safe future upgrades |
| 1 | `Tables/01_AppUser.sql` | `AppUser` | Owner aur Staff ke accounts, PIN hash, role (`OWNER`/`STAFF`), language |
| 2 | `Tables/02_UserDevice.sql` | `UserDevice` | Paired Android/Windows devices aur E2EE public keys |
| 3 | `Tables/03_Customer.sql` | `Customer` | Customer naam, phone, aur live `UdhaarBalance` |
| 4 | `Tables/04_Supplier.sql` | `Supplier` | Supplier naam, phone, aur payable balance |
| 5 | `Tables/05_Item.sql` | `Item` | Item naam, regional aliases (`["chini","sugar"]`), unit |
| 6 | `Tables/06_ItemRateHistory.sql` | `ItemRateHistory` | Har item ke last 10 sale/purchase rates |
| 7 | `Tables/07_Bill.sql` | `Bill` | Har bill (Sale, Purchase, Expense, Galla In/Out, Adjustment) |
| 8 | `Tables/08_BillItem.sql` | `BillItem` | Har `Bill` ke andar ke items, quantity, unit, rate |
| 9 | `Tables/09_ActivityLog.sql` | `ActivityLog` | Har create, soft-delete, day-lock, USB import ka permanent log |
| 10 | `Tables/10_SyncQueue.sql` | `SyncQueue` | Offline sync packets ki queue (P2P / Drive-By sync ke liye) |

## Indexes & Queries
- `Indexes/01_PerformanceIndexes.sql`: 5–10 years data par `< 1 sec` reports ke liye indexes.
- `Queries/01_BillAndRoleIsolation.sql`: Active bills fetch karna (Staff se purchase rates hide karke).
- `Queries/02_GallaAndProfitSummary.sql`: Live Galla (`Cash-in-Hand`) aur Net Profit query.
- `Queries/03_UdhaarReport.sql`: Pending customer udhaar recovery list.
