# Database Architecture, Tables, Stored Procedures & Retention Guidelines (SQL Server)

> **Observed Data Stack:** CQRS Split (`CommandDbContext` / `QueryDbContext`), EF Core Interceptors (`AuditInterceptor`, `OfficeIdInterceptor`, `TenantCodeInterceptor`), `StoredProcedureService` (`FromSqlRaw` + `Dapper`).

---

## 1. Table Creation Standards (`CREATE TABLE`)

Every new table MUST follow these world-class financial database rules:

1. **Naming & Schema:**
   - Use explicit schema (`dbo.` or module schema like `acct.`, `inv.`) and singular `PascalCase` table names (e.g., `dbo.Voucher`, `dbo.LedgerEntry`).
   - Primary Key: `PK_<TableName>`; Foreign Key: `FK_<ChildTable>_<ParentTable>_<Column>`; Unique: `UQ_<TableName>_<Columns>`; Index: `IX_<TableName>_<Columns>`.
2. **Strict Data Types (Financial Grade):**
   - **IDs:** Native `UNIQUEIDENTIFIER` (`Guid`) or `BIGINT` — **never** `VARCHAR(36)` for GUIDs.
   - **Money / Amounts:** `DECIMAL(18, 2)` (or `DECIMAL(18, 4)` for rates) — **NEVER** `FLOAT` or `REAL`.
   - **Dates:** `DATETIMEOFFSET(7)` or `DATETIME2(7)` stored in **UTC** (or consistent `IDateHandler` standard).
   - **Strings:** Bounded `NVARCHAR(n)` (`NVARCHAR(100)`, `NVARCHAR(500)`) — avoid `NVARCHAR(MAX)` unless storing large JSON/templates.
3. **Mandatory Audit, Multi-Tenant & Concurrency Columns:**
   Every transactional/master table MUST include:
   ```sql
   CREATE TABLE dbo.SampleLedger
   (
       Id              UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_SampleLedger PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
       TenantCode      NVARCHAR(20)     NOT NULL,
       OfficeId        UNIQUEIDENTIFIER NOT NULL,
       Code            NVARCHAR(50)     NOT NULL,
       OpeningBalance  DECIMAL(18, 2)   NOT NULL CONSTRAINT DF_SampleLedger_OpeningBalance DEFAULT (0.00),
       IsActive        BIT              NOT NULL CONSTRAINT DF_SampleLedger_IsActive DEFAULT (1),
       IsDeleted       BIT              NOT NULL CONSTRAINT DF_SampleLedger_IsDeleted DEFAULT (0),
       CreatedBy       NVARCHAR(100)    NOT NULL,
       CreatedOn       DATETIME2(7)     NOT NULL CONSTRAINT DF_SampleLedger_CreatedOn DEFAULT SYSUTCDATETIME(),
       UpdatedBy       NVARCHAR(100)    NULL,
       UpdatedOn       DATETIME2(7)     NULL,
       RowVersion      ROWVERSION       NOT NULL,

       CONSTRAINT UQ_SampleLedger_Tenant_Code UNIQUE (TenantCode, Code),
       CONSTRAINT CK_SampleLedger_OpeningBalance CHECK (OpeningBalance >= 0)
   );
   GO
   ```
   *(Use `NEWSEQUENTIALID()` or UUIDv7 for clustered `UNIQUEIDENTIFIER` PKs to eliminate B-tree page splits.)*

---

## 2. Indexing & Query Performance Rules

1. **Zero Queries Inside Loops:**
   - Never execute EF Core queries or SP calls inside `foreach` / `for` loops. Batch using `Contains(...)` / `OPENJSON` / **Table-Valued Parameters (TVPs)**.
2. **Zero `N+1` Queries:**
   - Always project only needed columns (`Select(x => new Dto(...))`) on `QueryDbContext` with `.AsNoTracking()`.
3. **Mandatory Pagination:**
   - Every list SP/query MUST enforce `@PageNumber` & `@PageSize` (capped by config, e.g., max `100`) using `OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY` (or Keyset pagination for >100k rows).
4. **Filtered & Covering Indexes:**
   - Create filtered indexes for soft-delete & multi-tenant lookups:
     ```sql
     CREATE NONCLUSTERED INDEX IX_SampleLedger_Tenant_Office_Active
     ON dbo.SampleLedger (TenantCode, OfficeId)
     INCLUDE (Code, OpeningBalance)
     WHERE IsDeleted = 0 AND IsActive = 1;
     ```

---

## 3. World-Class Stored Procedure Standards (`CREATE OR ALTER PROCEDURE`)

1. **Naming:** `dbo.usp_<Module>_<Action>` (e.g., `dbo.usp_Ledger_GetPaged`).
2. **Mandatory Boilerplate:**
   - `SET NOCOUNT ON;` at top (prevents extra network `DONE_IN_PROC` packets).
   - `SET XACT_ABORT ON;` for any write SP so runtime errors auto-abort cleanly.
   - Full `TRY ... CATCH` with `IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;` and `THROW;` (never swallow SQL errors).
3. **Zero SQL Injection:**
   - Never concatenate user strings into `EXEC(...)`. Always use typed parameters or `sp_executesql`.
4. **No `WITH (NOLOCK)` on Financial / Transactional Queries:**
   - `NOLOCK` causes dirty reads, phantom rows, and missing rows. Use `READ COMMITTED SNAPSHOT ISOLATION (RCSI)` at the DB level instead.

**Golden Template:**
```sql
CREATE OR ALTER PROCEDURE dbo.usp_Ledger_GetPaged
    @TenantCode NVARCHAR(20),
    @OfficeId   UNIQUEIDENTIFIER,
    @PageNumber INT = 1,
    @PageSize   INT = 25
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 25;

    SELECT
        l.Id,
        l.Code,
        l.OpeningBalance,
        COUNT(1) OVER() AS TotalCount
    FROM dbo.SampleLedger AS l
    WHERE l.TenantCode = @TenantCode
      AND l.OfficeId = @OfficeId
      AND l.IsDeleted = 0
    ORDER BY l.CreatedOn DESC, l.Id DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO
```

---

## 4. Data Retention, Archival & Maintenance Policy

| Data Category | Hot DB Retention | Archive / Purge Strategy |
|---|---|---|
| **Financial Vouchers / Ledgers / Tax** | Minimum **8 Years** (Statutory Compliance) | Partition by Fiscal Year; move >3 yr closed years to `dbo.<Table>_Archive` or read-only filegroup. |
| **Audit Logs / Serilog DB Sink** | **90 Days** Hot → **2 Years** Cold/Blob | Scheduled chunked purge (`DELETE TOP (5000)` in loop with `WAITFOR DELAY '00:00:01'`) to avoid transaction log bloat. |
| **Idempotency Keys / Temp Tokens** | **24 – 72 Hours** | Automated daily SQL Agent / Hangfire job deleting expired rows in batches of `5000`. |
| **Soft-Deleted Master Records (`IsDeleted = 1`)** | **1 Year** (Audit trail preserved) | Never hard-delete referenced masters; keep FK integrity intact. |

- **Reversible Migrations:** Every EF Core migration / SQL script MUST include a tested `Down()` / rollback script before PR approval.
