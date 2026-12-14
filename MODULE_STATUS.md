# PrathamNidhi — Module Status & Phase Handover

**Last Updated:** 2026-12-14 (Windows Phase 6E Complete • Shadow Snapshot, Named Pipe IPC, Offline TTS & Backup UI • Ready for Android Phase 7A)  
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Baseline Version:** `v1.0.0`  
**Audit Tracker:** [`Document/00_Project_Audit_Tracker_v1.0.0.md`](./Document/00_Project_Audit_Tracker_v1.0.0.md)

---

## 1. Completed Documentation & Governance

### A. Project Documentation (`Document/`)
- **Step 0 — Audit & Change Plan + Master Tracker:**
  - [`Document/00_Project_Audit_Tracker_v1.0.0.md`](./Document/00_Project_Audit_Tracker_v1.0.0.md): Master version matrix, change log (`CHG-001` → `CHG-015`), and audit compliance checklist (`AUD-01` → `AUD-11`).
  - [`Document/00_Audit_and_Change_Plan_v1.0.1.md`](./Document/00_Audit_and_Change_Plan_v1.0.1.md): Audit summary and downstream priority plan.
- **Step 1 — Project Scope (`APPROVED / LOCKED`):**
  - [`Document/01_Project_Scope_v1.0.0.md`](./Document/01_Project_Scope_v1.0.0.md): Bilingual (`-EN` + `-HI`) AS-IS, TO-BE, In-Scope (`A`–`E`), Out-of-Scope, and sign-off block.
- **Step 2 — BRD & Compatibility BOM (`COMPLETE / APPROVED`):**
  - [`Document/02_BRD_v1.0.0.md`](./Document/02_BRD_v1.0.0.md): Bilingual Business Requirements (`BR-01` → `BR-32`), workflows (`WF-01` → `WF-07`), and RTM.
  - [`Document/02_BRD_v1.0.0_BOM.md`](./Document/02_BRD_v1.0.0_BOM.md): Hardware/Software/Printer compatibility BOM (Android, Windows `.exe`, `.hdbx`, Local IPC, E2EE P2P, `Recovery_Key.txt`, 58mm/80mm Thermal + A4 PDF).
- **Step 3 — SRS & Implementation Plan (`Complete`):**
  - [`Document/03_SRS_v1.0.0.md`](./Document/03_SRS_v1.0.0.md): Functional/technical specs (`BR-01` → `BR-34`, 1:1 clean mapping), NFRs, and RTM.
  - [`Document/Implementation_Plan.md`](./Document/Implementation_Plan.md): Consolidated `C-001` → `C-015` implementation plan and workflows (`WF-01` → `WF-07`).
- **Step 4 — Architecture & DB (`Complete`):**
  - [`Document/04_Architecture_DB_v1.0.0.md`](./Document/04_Architecture_DB_v1.0.0.md): Simple, example-driven bilingual (`-EN` + `-HI`) architecture covering `.NET 10 (LTS)` + `Kotlin` + `SQLCipher .hdbx` 10-table SQL DDL, 24-language UI & modular offline voice packs (`BR-33`), GIGW 3.0 / WCAG 2.1 AA screen reader accessibility (`BR-34`), Local IPC, and E2EE P2P sync.
- **Step 5 — QA & UAT (`Complete`):**
  - [`Document/05_Test_Cases_UAT_v1.0.0.md`](./Document/05_Test_Cases_UAT_v1.0.0.md): Simple, example-driven test suite (`TC-01` → `TC-36`, `UAT-01` → `UAT-07`) covering `BR-01` → `BR-34`, 24-language RTL, and TalkBack/Narrator accessibility.

### B. Engineering Guidelines & Rules (Imported from `D:\PrathamDocs`)
- [`GEMINI.md`](./GEMINI.md), [`GUIDELINES.md`](./GUIDELINES.md), [`MODULE_STATUS.md`](./MODULE_STATUS.md), and [`.agent/rules/prathamnidhi-rules.md`](./.agent/rules/prathamnidhi-rules.md).
- [`code-guidelines-main/`](./code-guidelines-main/README.md) (Clean Architecture, `.NET`, Git, Security).
- [`docs/coding-guidelines/`](./docs/coding-guidelines/README.md) (PR Checklist, React, .NET Core, Database, Security & Compliance).

---

## 2. Phase 6A Completed (Windows `.NET 10 LTS` Foundation)
- **Solution & Future-Proof Config:** [`windows/PrathamNidhi.slnx`](./windows/PrathamNidhi.slnx), [`windows/Directory.Build.props`](./windows/Directory.Build.props) (1-line `.NET 10` → `.NET 11` upgrade), `.editorconfig`, `.gitignore`.
- **Clean Architecture Layers:** `PrathamNidhi.Core` (pure entities/interfaces), `PrathamNidhi.Application` (`InitDatabaseUseCase`, `SaveBillUseCase` + input validation), `PrathamNidhi.Utils` (`PinHashHelper`), `PrathamNidhi.Infrastructure` (SQLCipher `.hdbx` `AppDbContext`, 10-Table `SchemaSql`, `RecoveryKeyService`), `PrathamNidhi.Desktop` (`ThemeTokens.xaml` PrathamDocs Saffron Palette), `PrathamNidhi.Tests` (10/10 Unit + Smoke + Validation tests).
- **Database Project, Guides & User Manual:** [`database/README.md`](./database/README.md) (10 tables + queries), [`docs/DEVELOPER_GUIDE_EN_HI.md`](./docs/DEVELOPER_GUIDE_EN_HI.md), [`docs/user-manual/USER_MANUAL_EN_HI.md`](./docs/user-manual/USER_MANUAL_EN_HI.md) (with real screenshot `01_desktop_home.png`), and [`docs/qa/PrathamNidhi_QA_Tracker.csv`](./docs/qa/PrathamNidhi_QA_Tracker.csv).

## 3. Phase 6B Completed (Onboarding, Auth & Day-Lock)
- **Use Cases:** `OwnerLoginUseCase` (4–8 digit PIN, 5-try `PIN_FAILED` lockout, `Recovery_Key.txt` unlock), `ClockTamperingGuard` (`CLOCK_TAMPERING`), `DayLockAndAdjustmentUseCase` (`11:59 PM` `IsLocked = 1`, `SoftDelete`, `Adjustment` via `RefBillId`).
- **Infrastructure & DB:** `SqlCipherActivityLogRepository`, `SqlCipherDayLockRepository`, `SqlCipherAuthRepository`, `database/Queries/04_DayLockAndActivityQueries.sql`.
- **Pure WPF UI:** `AuthWorkspaceWindow.xaml` & `.cs` wired to `Get Started →` with zero hardcoded text/colors.

## 4. Phase 6C Completed (3-in-1 Entries, Cashflow, Auto-Learn & Print)
- **Use Cases:** `RecordEntryUseCase`, `GetBusinessSummaryUseCase` (role-isolated profit/purchase hiding), `ParseQuickEntryUseCase` (`Rahul 500 chai udhaar`).
- **Infrastructure & SQL:** `SqlCipherCustomerRepository`, `SqlCipherItemRepository` (last-10 `ItemRateHistory`), `SqlCipherSummaryRepository`, `ReceiptFormatter` (Thermal + A4 HTML), `database/Queries/05_CashflowAndItemQueries.sql`.
- **Pure WPF UI:** `DailyEntryWindow.xaml` & `.cs` wired from `AuthWorkspaceWindow`.

## 5. Phase 6D Completed (24 Languages, Accessibility, Backup & SyncQueue)
- **24 Languages + RTL:** `SupportedLocales.cs` (`en`, `hi`, `mwr`, `ur` RTL + 20 8th-Schedule), `mwr.json`, `ur.json`, automatic `FlowDirection.RightToLeft`.
- **GIGW 3.0 Accessibility:** `AccessibilitySettings`, `A−`/`A+` font scaling, High Contrast toggle in `MainWindow.xaml`.
- **Backup & E2EE Sync:** `EncryptedBackupService` (7-day `BACKUP_PENDING`), `SyncCryptoHelper` (AES-256-GCM), `SqlCipherSyncQueueRepository`, `database/Queries/06_SyncAndBackupQueries.sql`.

## 6. Windows Phase 6E Completed (Shadow Recovery, Local IPC & Offline Voice)
- **Shadow Recovery:** `ShadowSnapshotService.cs` + `RecoveryCoordinatorUseCase.cs` (read-only `.hdbx.bak` snapshots + auto-restore).
- **Zero-Port Local IPC:** `NamedPipeIpcServer.cs` (`PrathamNidhi_IPC` Windows Named Pipe, zero open localhost HTTP ports).
- **Offline Voice & Backup UI:** `WindowsSapiSpeechService.cs` (zero-dependency SAPI5 TTS) + `Export Encrypted Backup` button in `AuthWorkspaceWindow`.

## 7. Windows Phase 6F Completed (Pending User Review & `main` Merge)
- **Fast Auth & Session:** View/Hide + Confirm PIN in `AuthWorkspaceWindow`, `SessionPreferenceService` (`Keep me unlocked today` + saved locale), direct launch to `DailyEntryWindow`.
- **Shop, Staff, Khata & Reports:** `ShopProfileWindow` (custom Shop Name on Thermal/PDF), `StaffManagementWindow` (Staff PIN + 24-language preference + profit isolation), `CustomerKhataWindow` (1-tap Jama), `CustomerHistoryWindow`, `ReportsWindow` (Today/Month/FY/Custom + Excel CSV & PDF).
- **Offline Voice AI, Shortcuts & 24 Languages:** `WindowsSapiSpeechService.ListenOnceAsync`, `ParseQuickEntryUseCase` (`OpenReports`, `OpenKhata`, `CustomerHisab`, `RecordJama`, `PaymentMode.Upi`), `F1/F2/F3/Ctrl+S/M/P` shortcuts, live Customer/Item suggestions, `IndicTransliterator`, all 24 `i18n/*.json` + `scripts/sync-i18n.ps1` (**26/26 tests PASS**).

## 7. Next Pending / Future Phases
- **Android App (Kotlin + Jetpack Compose):** Clean Architecture (`core-domain` → `core-application` → `core-infrastructure` → `app`), SQLCipher `.hdbx`, `DeviceAdminReceiver` kiosk lock, TalkBack, 24 languages, and Bluetooth/Wi-Fi Direct / E2EE P2P sync.
- **Phase 7 (SuperAdmin Anonymous Count & Notice/Ad Strip — `BR-35`):** Background anonymous install/online heartbeat (`0 KB` shop data, skips offline) + non-intrusive notice/ad toggle managed from SuperAdmin dashboard.
