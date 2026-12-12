# Engineering Architecture & Coding Guidelines (Master Standard)

This folder (`docs/coding-guidelines/`) is the **single, unified, deduplicated standard** for all projects (**React**, **.NET Core 9**, **Database (SQL Server)**, and **Security**). It consolidates all rules from `code-guidelines-main`, `mpfsts-react`, `finance-product-backend`, and the **Daily Code Review Checklist (Ritesh Gite)**.

## Documents Index

1. **[00_Master_PR_And_Code_Review_Checklist.md](./00_Master_PR_And_Code_Review_Checklist.md)** — Non-negotiable Auditor Rules (15-line method limit, non-nullable DI constructors, GUID case preservation), Git Branching & Pre-Push Gate, Testing Strategy, and full A–I PR Review Checklist.
2. **[01_React_Architecture_And_Guidelines.md](./01_React_Architecture_And_Guidelines.md)** — Feature-modular React + TypeScript Strict + TanStack Query + Joi + `i18next` + WCAG Accessibility + Config-driven UI.
3. **[02_DotNetCore_Architecture_And_Guidelines.md](./02_DotNetCore_Architecture_And_Guidelines.md)** — .NET 9 Clean Architecture (`Core`, `Application`, `Infrastructure`, `Api`), CQRS (`Mediator` + `Ardalis.Result`), `.editorconfig` + Case Conventions, `IOptions<T>`, and Serilog structured logging.
4. **[03_Database_Architecture_And_Guidelines.md](./03_Database_Architecture_And_Guidelines.md)** — Financial-grade `CREATE TABLE`, `usp_` Stored Procedures, `NO NOLOCK` / `NO LOOP QUERIES`, Indexing, Pagination, and 8-Year / Chunked Data Retention policy.
5. **[04_Security_And_Compliance_Guidelines.md](./04_Security_And_Compliance_Guidelines.md)** — Zero hard-coded secrets, OIDC + Casbin RBAC, Antiforgery/HSTS/CORS, Joi + FluentValidation, PII Log Sanitization, and CVE scanning.
