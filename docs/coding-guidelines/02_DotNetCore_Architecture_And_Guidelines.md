# .NET Core 9 Clean Architecture & Coding Guidelines (`finance-product-backend`)

> **Observed Solution Structure:** `Finance.Core` ← `Finance.Application` ← `Finance.Infrastructure` ← `Finance.Api` + `Finance.Logging` + `Finance.Utils`.  
> **Core Packages:** `Mediator.Abstractions` (CQRS), `Ardalis.Result`, `Mapster`, `EF Core` (`CommandDbContext` / `QueryDbContext`), `Dapper`, `Casbin`, `Serilog`, `Scalar.AspNetCore`.

---

## 1. Clean Architecture Dependency Rules

| Project | Allowed Dependencies | Forbidden Dependencies |
|---|---|---|
| `Finance.Core` | None (Pure C# Entities, ValueObjects, Abstractions) | EF Core, Dapper, AspNetCore, Serilog |
| `Finance.Application` | `Finance.Core`, `Finance.Utils`, `Mediator.Abstractions`, `Ardalis.Result` | `DbContext`, `HttpContext`, Concrete Services |
| `Finance.Infrastructure` | `Finance.Core`, `Finance.Application`, `Finance.Logging`, `EF Core`, `Dapper` | `Finance.Api`, `Endpoint` classes |
| `Finance.Api` | All projects (Composition Root, Minimal Endpoints, Middleware) | Direct `CommandDbContext` queries inside Endpoints |

---

## 2. Naming & Formatting Standards (`.editorconfig` + Case Convention)

- **Namespaces, Classes, `sealed class`, `record`, `enum`, `struct`, Methods, Properties:** `PascalCase`.
- **Interfaces:** Always prefix with `I` (e.g., `IAuditRepository`, `IQueryDbContext`).
- **Constants (`const`) & `public static` fields:** `PascalCase` (e.g., `MaxRetryCount`).
- **Private `static` fields:** `s_camelCase` (e.g., `s_defaultTimeout`).
- **Private / `internal` instance fields:** `_camelCase` (e.g., `_userInfoAccessor`).
- **No `ALL CAPS` Identifiers:** Never write `UDISECode` or `GSTINNumber` — write `UdiseCode`, `GstinNumber`.
- **Explicit Types & Allman Braces:** Prefer explicit types over `var` (`csharp_style_var_* = false`); `{` always on a new line; 4-space indentation.

---

## 3. Non-Negotiable Code Quality & Auditor Rules

### Rule 1: Maximum 15 Lines Per Method (Excluding Braces)
Any method exceeding **15 lines** (e.g., long middleware, endpoint handlers, or service methods) MUST be decomposed into focused private helper methods.

**Good (<= 15 lines per method):**
```csharp
public async Task InvokeAsync(HttpContext context, IAuthUser authUser, IEnforcer enforcer, IQueryDbContext dbContext)
{
    Endpoint? endpoint = context.GetEndpoint();
    if (ShouldBypassAuthorization(endpoint))
    {
        await _next(context);
        return;
    }

    FeatureAuthorizationMetadata metadata = GetRequiredMetadata(endpoint!);
    if (!await AuthorizeRequestAsync(context, authUser, enforcer, dbContext, metadata))
    {
        return;
    }

    await _next(context);
}
```

### Rule 2: Zero Nullable Constructor Parameters in DI Services
Services registered in `IServiceCollection` MUST accept **non-nullable** dependencies and guard with `ArgumentNullException.ThrowIfNull(...)`. Never pass optional/nullable dependencies into DI constructors.

### Rule 3: Never Mutate GUID / UUID String Casing
Never call `.ToLower()`, `.ToLowerInvariant()`, `.ToUpper()`, or `.ToUpperInvariant()` on a `Guid` converted to `string`. Compare `Guid` values directly, or pass `id.ToString()` unchanged.

---

## 4. 100% Configuration-Driven Design (`IOptions<T>`)

- **Never** hard-code timeouts, page sizes, retry counts, file size limits, cache TTLs, or external URLs.
- Bind strongly typed `Options` classes with `.BindConfiguration("...")`, `.ValidateDataAnnotations()`, and `.ValidateOnStart()`.
- Keep environment-specific settings cleanly separated (`appsettings.json`, `appsettings.{Env}.json`, `serilog.{Env}.json`).

---

## 5. CQRS, `Ardalis.Result`, APIs & Reliability

1. **Commands vs Queries:**
   - Writes use `ICommandDbContext` (`CommandDbContext`) with `AuditInterceptor`, `OfficeIdInterceptor`, and `TenantCodeInterceptor`.
   - Reads use `IQueryDbContext` (`QueryDbContext`) with `.AsNoTracking()` or `IStoredProcedureService`.
2. **Consistent Error Contracts:**
   - Return `Result<T>` (`Ardalis.Result`) from Application handlers; map uniformly to RFC 7807 `ProblemDetails` in Endpoints.
3. **Resilience & Idempotency:**
   - External HTTP calls MUST use `HttpClientFactory` with configured **Timeout**, **Retry with Exponential Backoff**, and **Circuit Breaker**.
   - State-changing financial/payment POST endpoints MUST require and validate an `Idempotency-Key` header.
4. **Structured Logging (`Finance.Logging.ILogger`):**
   - Always use message templates (`_logger.LogInformation("Voucher {VoucherId} posted for Office {OfficeId}", voucherId, officeId);`) — **never** string interpolation (`$"..."`).
