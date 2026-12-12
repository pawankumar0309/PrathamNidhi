# PrathamNidhi Engineering Guidelines (Quick Reference)

Detailed standards live in [`code-guidelines-main/`](./code-guidelines-main/README.md) and [`docs/coding-guidelines/`](./docs/coding-guidelines/README.md).

## 1. Folder & Layer Boundaries (Clean Architecture)
- **`domain/`**: Pure entities, validation rules, config limits, repository interfaces. Zero UI, database-driver, or OS-framework imports.
- **`application/`**: Use cases (e.g., `SaveTransactionUseCase`, `AutoDayLockUseCase`, `SyncDeltaUseCase`, `ParseVoiceEntryUseCase`) orchestrating domain rules.
- **`infrastructure/`**: Adapters (`.hdbx` encrypted vault & SQLite/TDE driver, Local IPC Named Pipes / Binder, E2EE P2P Sync Engine, Bluetooth/Wi-Fi Direct, ESC/POS & A4 PDF printers, offline Voice VAD/ASR, `i18n/en.json` & `hi.json`).
- **`presentation/`**: UI screens, `features/<module>/`, `components/`, `layouts/`, and state hooks/view-models.
- **Readable File & Function Size:** Keep UI screen/component files **<= 150 lines** (sub-components ideally **50–120 lines**) and pure helpers/functions **<= 15–20 lines** (braces/blank lines excluded). Extract state/side-effects into hooks/view-models and UI sections into `presentation/features/<module>/`.

## 2. Bilingual, Offline-First & Accessibility Rules
- All user-facing strings must live in localization config (`en.json` / `hi.json`) — never hardcode multi-language conditionals inside UI components.
- Core billing, voice entry, `.hdbx` storage, and printing must work **100% offline** with zero network dependency.
- Handle async operations safely with `try / catch / finally` so loading states never get stuck, and surface the 7 defined offline error states (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`) consistently.

## 3. Security, Privacy & Vault Rules (`PrathamNidhi`)
- **Zero Data Tracking:** Strictly zero telemetry, zero analytics, zero third-party tracking SDKs, and zero cloud storage.
- **No Exposed `.mdf` / `.db`:** All data resides in the hardware-bound `.hdbx` vault with TDE, field-level role isolation (hide purchase rates & profit dashboards from Staff), and append-only audit logs.
- **Local IPC Only:** Use Windows Named Pipes / Android Binder (`LocalSocket`) — zero open localhost HTTP ports.
- **No Back-Dating:** Enforce Auto-Midnight Day-Lock (`11:59 PM`), soft-delete (`IsActive = 0`), and current-date-only `Adjustment / Wapsi` entries.

## 4. Plan-First, Verification & Commit Gate
- **Plan First & Confirm:** Read `GUIDELINES.md`, `MODULE_STATUS.md`, and `.agent/rules/prathamnidhi-rules.md` before starting any task, inspect relevant `Document/` specs, propose a concise plan, and wait for user confirmation before editing code.
- **Verify Before Done:** Run the project's linter (`--max-warnings 0`), unit/integration tests, security/dependency audit, and production build before reporting completion.
- **Branch & Ask-Before-Commit:** Create a backup/feature branch when requested, clean up any temporary test artifacts, and always ask for user confirmation before committing or merging to `main`.
- **Phase Handover:** Update `MODULE_STATUS.md` (and `Document/00_Project_Audit_Tracker_v1.0.0.md` when docs change) at the end of every completed phase.
