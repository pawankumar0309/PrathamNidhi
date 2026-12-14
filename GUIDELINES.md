# PrathamNidhi Engineering Guidelines (Quick Reference)

Detailed standards live in [`code-guidelines-main/`](./code-guidelines-main/README.md) and [`docs/coding-guidelines/`](./docs/coding-guidelines/README.md).

## 1. Folder & Layer Boundaries (Clean Architecture)
- **`domain/`**: Pure entities, validation rules, config limits, repository interfaces. Zero UI, database-driver, or OS-framework imports.
- **`application/`**: Use cases (e.g., `SaveTransactionUseCase`, `AutoDayLockUseCase`, `SyncDeltaUseCase`, `ParseVoiceEntryUseCase`) orchestrating domain rules.
- **`infrastructure/`**: Adapters (`.hdbx` encrypted vault & SQLite/TDE driver, Local IPC Named Pipes / Binder, E2EE P2P Sync Engine, Bluetooth/Wi-Fi Direct, ESC/POS & A4 PDF printers, offline Voice VAD/ASR, `i18n/en.json` & `hi.json`).
- **`presentation/`**: UI screens, `features/<module>/`, `components/`, `layouts/`, and state hooks/view-models.
- **Readable File & Function Size:** Keep UI screen/component files **<= 150 lines** (sub-components ideally **50–120 lines**) and pure helpers/functions **<= 15–20 lines** (braces/blank lines excluded). Extract state/side-effects into hooks/view-models and UI sections into `presentation/features/<module>/`.

## 2. Bilingual, Offline-First & Accessibility Rules
- **Single Source of Truth (Zero Hardcoding):** Change once, update everywhere:
  - **Messages / Labels / Errors:** `i18n/*.json` via `IAppTextService` (never hardcode in `.cs`).
  - **Colors / Theme:** `Theme/ThemeTokens.xaml` (never hardcode `#HEX` in views).
  - **`.NET` Version:** `windows/Directory.Build.props`.
  - **DB Paths / Env:** `AppEnvironmentPaths.cs`.
  - **Schema & Queries:** `SchemaSql.cs` synced with `database/`.
- Core billing, voice entry, `.hdbx` storage, and printing must work **100% offline** with zero network dependency.
- Handle async operations safely with `try / catch / finally` so loading states never get stuck, and surface the 7 defined offline error states (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`) consistently.

## 3. Security, Privacy & Vault Rules (`PrathamNidhi`)
- **Zero Data Tracking:** Strictly zero telemetry, zero analytics, zero third-party tracking SDKs, and zero cloud storage.
- **No Exposed `.mdf` / `.db`:** All data resides in the hardware-bound `.hdbx` vault with TDE, field-level role isolation (hide purchase rates & profit dashboards from Staff), and append-only audit logs.
- **4-Environment DB Isolation (`DEV` / `TEST` / `STAGING` / `PROD`):** Keep separate `.hdbx` paths per environment (`dev\prathamnidhi_dev.hdbx`, `%Temp%\prathamnidhi_test_*`, `staging\prathamnidhi_staging.hdbx`, `prod\prathamnidhi.hdbx`) so development, testing, and pre-prod UAT (`Staging`) never touch real user `Production` data.
- **Local IPC Only:** Use Windows Named Pipes / Android Binder (`LocalSocket`) — zero open localhost HTTP ports.
- **No Back-Dating:** Enforce Auto-Midnight Day-Lock (`11:59 PM`), soft-delete (`IsActive = 0`), and current-date-only `Adjustment / Wapsi` entries.

## 4. Plan-First, Verification, UI Smoke & `main` Push Gate
- **Plan First & Confirm:** Read `GUIDELINES.md`, `MODULE_STATUS.md`, and `.agent/rules/prathamnidhi-rules.md` before starting any task, inspect relevant `Document/` specs, propose a concise plan, and wait for user confirmation before editing code.
- **Input Validation & Negative Tests:** Validate all user/voice/API inputs (non-empty strings, valid `yyyy-MM-dd` dates, non-negative amounts, positive quantities) and include negative unit tests.
- **Verify Before Done + All-Screen UI Smoke:** Run `dotnet build --configuration Release` (0 warnings), `dotnet test --configuration Release` (100% unit + **all-screen XAML STA smoke** pass — every WPF Window must instantiate without `XamlParseException` or missing `ThemeTokens` brushes), `dotnet list package --vulnerable` (0 vulnerabilities), and launch the Desktop UI to capture & verify a live screenshot (cleaning up temp files afterwards).
- **Tracker, User Manual (with Screenshots), DB Project & `main` Push Gate:**
  - Update `database/` whenever tables or queries change (`README.md`, `Tables/*.sql`, `Queries/*.sql`).
  - Update `docs/DEVELOPER_GUIDE_EN_HI.md` (English + Hinglish) when dev setup or architecture changes.
  - Update `docs/user-manual/USER_MANUAL_EN_HI.md` (English + Hinglish) with **real UI screenshots** (`docs/user-manual/screenshots/*.png`) and a **Self-Check Checklist** for every new feature.
  - **NEVER commit directly on `main`:** Always work on `feature/<kebab-case>` or `bugfix/<kebab-case>` branches first, update `docs/qa/PrathamNidhi_QA_Tracker.csv` and `MODULE_STATUS.md` after every phase, and merge/push to `main` **ONLY after explicit user confirmation**.
