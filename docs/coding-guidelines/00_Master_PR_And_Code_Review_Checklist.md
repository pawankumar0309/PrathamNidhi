# Master Engineering Standards, Git Gate & PR Review Checklist

> **Single Source of Truth:** This folder (`docs/coding-guidelines/`) is the unified, deduplicated standard for **React**, **.NET Core 9**, **Database (SQL Server)**, and **Security**. It supersedes older duplicate drafts and aligns 100% with **Ritesh Gite's Daily Code Review Checklist** and **Auditor Remarks**.

---

## 1. Non-Negotiable Auditor Rules (Zero-Tolerance)

| # | Rule | Enforcement Standard |
|---|---|---|
| 1 | **15-Line Method Limit** | No method/function may exceed **15 lines of code (excluding braces)**. Split large logic into small, single-purpose private helpers/hooks. *(Supersedes older 20–30 line rule.)* |
| 2 | **Non-Nullable DI Constructors** | Services registered in a DI container MUST **NEVER** accept nullable (`?`) constructor parameters. Use `ArgumentNullException.ThrowIfNull(...)`. |
| 3 | **Never Mutate GUID/UUID Casing** | **NEVER** call `.ToLower()`, `.ToUpper()`, or case-conversion on GUID/UUID strings. Pass `Guid` directly or `.ToString()` unchanged. |
| 4 | **100% Config-Driven** | Zero magic numbers, URLs, timeouts, limits, or feature toggles in code. Externalize to `appsettings.*.json` (`IOptions<T>`) / `.env` (`requireEnv`). |
| 5 | **SOLID Principles Strictly Enforced** | Single Responsibility per class/hook, Open/Closed via interfaces/registries, Dependency Inversion (`Core` ← `Application` ← `Infrastructure`). |
| 6 | **Accessibility (a11y) Basics** | Every UI control MUST have explicit `<label>`/`aria-label`, full keyboard navigation (`Tab`/`Enter`/`Esc`), and WCAG AA contrast. |

---

## 2. Git Branching, Commits & Pre-Push Build Gate

1. **Zero-Error Gate (Mandatory Before Commit/Push):**
   - **Frontend:** `tsc -b` (0 errors), `npm run lint` (0 errors), `npm test` (100% pass), `npm run build` (pass), `npm audit --omit=dev` (0 Critical/High CVEs).
   - **Backend:** `dotnet build` (0 errors), `dotnet test` (100% pass), `dotnet list package --vulnerable --include-transitive` (0 Critical/High CVEs).
2. **Branching:**
   - `main` (Production-ready only) | `qa` / `uat` | `feature/<kebab-case>` | `bugfix/<kebab-case>` | `hotfix/<kebab-case>`.
3. **Commit Format:**
   - `[<MODULE_NAME>]-<feature|fix|refactor|cleanup|docs>: Clear plain-English summary` (or Conventional Commits `feat(scope): ...`).
4. **Change Tracking:**
   - Log completed changes in `ChangeLog.md` / `PrathamDocs_QA_Tracker.csv` and new requests in `ChangeRequests.md`.

---

## 3. Unified Testing Strategy

| Layer / Type | Target Coverage | Mandatory Assertions |
|---|---|---|
| **Domain & Application Unit Tests** | **80%+** (`01_Domain`, `02_Application`) | Happy path + empty/null/boundary guards + business rules |
| **Security & Infra Tests** | Critical paths (`03_SecurityAndInfra`) | Invalid files/tokens rejected, PII sanitized, sanitization verified |
| **UI & i18n Parity Tests** | All locales (`04_UiAndI18n`) | **100% key parity** across `en` & `hi`, zero hard-coded UI strings |
| **Integration / E2E** | Core API, DB & UI journeys | Real DB/API contracts, pagination, error envelopes |

---

## 4. Daily Code Review Checklist (Sections A – I)

### A. PR Hygiene & Scope
- [ ] PR description clearly states **What / Why / How**.
- [ ] Diff size is focused and reasonable; no unrelated changes.
- [ ] Commit messages meaningful; **zero** secrets/keys committed.
- [ ] DB migrations/scripts reviewed and **reversible**.

### B. Architecture & Design
- [ ] Aligns with Clean Architecture (.NET) / Feature-Modular Architecture (React).
- [ ] Strict separation of concerns; zero tight coupling.
- [ ] Backward compatibility maintained; risky rollouts behind **Feature Flags**.

### C. Code Quality
- [ ] Readable, commented only for the *non-obvious why*; zero dead code or `TODO`s.
- [ ] **DRY** & **SOLID** respected; max nesting <= 3 levels (use early returns).
- [ ] All methods **<= 15 lines** (excluding braces).
- [ ] Error handling & edge cases covered (`Ardalis.Result` / `Result<T>`).
- [ ] Concurrency (`CancellationToken`, `RowVersion`) & structured Error/Warning logging present.

### D. Testing
- [ ] Unit tests added/updated for all new logic & edge cases; CI/local tests 100% green.

### E. Security & Compliance
- [ ] Input validation (Joi / FluentValidation) + Output encoding enforced.
- [ ] AuthN/AuthZ enforced (OIDC + Casbin RBAC + React `RouteGuard`/`hasPermission`).
- [ ] Zero hard-coded secrets; 0 Critical/High CVEs; **PII masked & logs sanitized**.

### F. Performance & Reliability
- [ ] Zero `N+1` queries; **zero DB queries inside loops** (use TVPs/batching).
- [ ] Pagination mandatory on list queries; lean transactions; caching configured.
- [ ] Timeouts, retries with backoff, & circuit breakers on external calls.

### G. API & Contract
- [ ] OpenAPI/Scalar spec updated; consistent error codes; Idempotency on state-mutating POSTs.

### H. UI / UX (React)
- [ ] Responsive; **Accessibility** (labels, keyboard, contrast); **i18n ready** (`en`/`hi`); loading/empty/error states.

### I. Deployment & Ops
- [ ] CI green; env configs safe; rollback plan & monitoring/alerts verified.

---

## 5. Audit Follow-up Protocol
- Any `High` or `Medium` finding MUST be closed within **1 business day** and verified in a follow-up audit.


---

## Mandatory QA Screenshot & Hinglish Verification Log Rule (Phase 29+)
- Har naye feature ya live UI test ke baad **screenshots** capture karke unke saath **proper Hinglish summary** (kya test kiya, kya input diya, aur kya output/pass mila) `docs/qa/` aur `PrathamDocs_QA_Tracker.csv` mein update karna zaroori hai.
- Koi bhi feature bina `npm audit --omit=dev` (0 vulnerabilities), `npm run lint` (0 errors/0 warnings), `npm test`, aur teeno builds (`build:dev`, `build:test`, `build:prod`) pass kiye `main` par merge nahi hoga.

- **Private Tech Blueprint Update (NEVER Push to Git)**: Har naye phase ke baad `docs/private/PrathamDocs_Private_Tech_Stack_And_Blueprint.md` (tech stack, NLU/AI details, full forms, aur Hinglish descriptions) ko update karna zaroori hai. Yeh file `docs/private/` mein hone ke kaaran `.gitignore` se protected hai aur kabhi Git mein push nahi hogi.
