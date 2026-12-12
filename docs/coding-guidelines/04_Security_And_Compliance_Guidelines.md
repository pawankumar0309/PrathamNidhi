# Security & Compliance Guidelines (Web + .NET API + Database)

> **Observed Security Stack:** OIDC (`oidc-client-ts`) + JWT Bearer + **Casbin RBAC** (`model.conf` + `FeatureAuthorizationMiddleware`) + `Antiforgery` + `HSTS` + `CORS` + `Serilog` + `jsencrypt` + `Joi`.

---

## 1. Zero-Tolerance Secrets & Configuration Rules

1. **Zero Hard-Coded Secrets:** Never commit connection strings, JWT signing keys, OIDC client secrets, RSA private keys, or SMTP passwords in `.cs`, `.ts`, `appsettings.json`, or `.env`.
2. **Environment & Vault Storage:**
   - **Local Dev:** `dotnet user-secrets` / `.env.local` (git-ignored).
   - **Staging / Prod:** Azure Key Vault / AWS Secrets Manager / Environment Variables injected at runtime.
3. **Fail-Fast Validation:** Validate required secrets at startup (`requireEnv` in React; `ValidateOnStart()` in .NET).

---

## 2. Authentication & Fine-Grained Authorization (RBAC)

1. **OIDC / JWT Verification:**
   - Validate `Issuer`, `Audience`, `Lifetime` (`ClockSkew <= 2 min`), and `SigningKey`.
   - Never trust client-supplied `UserId`, `OfficeId`, or `TenantCode` headers — always resolve them from verified claims (`IAuthUser` / `OfficeIdInterceptor` / `TenantCodeInterceptor`).
2. **Casbin Policy Enforcement (Deny-by-Default):**
   - Every new API endpoint MUST declare its feature/action metadata (`FeatureAuthorizationMetadata`) enforced by `FeatureAuthorizationMiddleware`.
   - Every new React route/action MUST be wrapped in `RouteGuard` + `hasPermission(feature, action)`.
3. **CSRF & Transport Security:**
   - Keep `UseHsts()`, `UseHttpsRedirection()`, and `UseAntiforgery()` enabled in `Program.cs`.
   - **Strict CORS:** Never use `AllowAnyOrigin()` with `AllowCredentials()`. Whitelist exact origins from `appsettings.{Env}.json`.

---

## 3. Input Validation, Output Encoding & File Upload Safety

1. **Dual-Layer Validation:**
   - **React:** `Joi` schemas (`schemas.ts`) before submission.
   - **.NET API:** FluentValidation / DataAnnotations on every Request DTO before entering `Mediator` handlers.
2. **Safe File Uploads (`FileEndpoints` / `FileStorageService`):**
   - Validate **MIME + Magic Bytes** (not just file extension), enforce configurable `MaxFileSizeBytes`, strip path traversal (`Path.GetFileName`), and store outside web root with generated GUID filenames (preserving exact GUID case).
3. **XSS & Injection Prevention:**
   - Never use `dangerouslySetInnerHTML` in React without `DOMPurify`.
   - Never use string concatenation in SQL (`FromSqlRaw` only with `SqlParameter` / `ParameterBuilder`).

---

## 4. PII Protection & Log Sanitization

1. **Sensitive Fields:** Passwords, JWT/OIDC tokens, Aadhaar, PAN, Bank Account Numbers, Mobile Numbers, and OTPs are classified as **Restricted PII**.
2. **Serilog Sanitization:**
   - Never log raw `Request.Body`, `Authorization` headers, or full user DTOs.
   - Mask PII before logging (e.g., `XXXX-XXXX-1234`) and configure Serilog `RequestInfoEnricher` to exclude `Authorization` and `Cookie` headers.
3. **Database PII:** Encrypt highly sensitive fields at rest when required by compliance, and never expose internal DB exception stack traces in API responses (`ProblemDetails` returns safe error codes only).

---

## 5. Dependency CVE & Supply-Chain Gate

Run before every release and in CI:
```bash
# .NET Backend
dotnet list package --vulnerable --include-transitive

# React Frontend
npm audit --omit=dev
```
- **0 Critical / High CVEs** allowed in production builds.
