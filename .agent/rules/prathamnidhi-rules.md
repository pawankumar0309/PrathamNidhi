# PrathamNidhi Workspace Rules (Auto-Loaded)

Follow these rules strictly on every task in `d:\ParthamNidhi`:

1. **Architecture & Clean Code**
   - Follow Clean Architecture layers: `domain` -> `application` -> `infrastructure` -> `presentation`.
   - Keep components and modules small: **max 150 lines** per UI screen/component file (sub-components ideally **50–120 lines**), **max 15–20 lines** per pure helper/function, and extract shared helpers instead of duplicating logic.
   - Follow [`code-guidelines-main/`](../../code-guidelines-main/README.md) and [`docs/coding-guidelines/`](../../docs/coding-guidelines/README.md) for `.NET`, database, Git branching/commit messages, and security.

2. **Bilingual Parity & Strings**
   - **Single Source of Truth (Zero Hardcoding):** Never hardcode messages in `.cs` (use `i18n/*.json` via `IAppTextService`), never hardcode `#HEX` colors in views (use `ThemeTokens.xaml`), keep `.NET` version in `Directory.Build.props`, and keep DB paths in `AppEnvironmentPaths.cs` so changing one place updates everywhere.
   - Maintain English (`-EN`) and Hindi (`-HI`) parity across documentation and UI.

3. **Security, Privacy & Git Hygiene**
   - **Zero Data Tracking / 100% Offline-First:** Zero telemetry, zero analytics, zero cloud storage, and zero third-party tracking SDKs.
   - **Vault & IPC Security:** No exposed `.mdf`/`.db` files (`.hdbx` hardware-bound TDE vault only); enforce 4-environment `.hdbx` isolation (`Development`, `Testing`, `Staging`, `Production`); Local IPC only (zero open localhost HTTP ports); enforce Auto-Midnight Day-Lock, field-level role isolation, and append-only audit logs.
   - **NEVER** stage, commit, or push `docs/private/`, `.env`, secrets, or `Recovery_Key.txt` test artifacts.

4. **Plan-First & Mandatory Verification Gate**
   - **Plan First & Confirm:** For every task, read `GUIDELINES.md`, `MODULE_STATUS.md`, and this rules file first, share a concise plan, and wait for user confirmation before editing code.
   - **Input Validation & UI Screenshot Smoke:** Always include negative input validation tests, and verify the Desktop UI launches cleanly with a screenshot check (cleaning up temp files automatically).
   - **Verify Before Done:** Run `dotnet build --configuration Release` (0 warnings), `dotnet test --configuration Release` (100% unit + smoke pass), and `dotnet list package --vulnerable` (0 vulnerabilities) before reporting completion.
   - **Tracker, User Manual (EN+Hinglish + Screenshots), DB Project & `main` Push Gate:**
     - Keep `database/` (`Tables/*.sql`, `Queries/*.sql`, `README.md`) in sync with `.hdbx` schema changes.
     - Keep `docs/DEVELOPER_GUIDE_EN_HI.md` and `docs/user-manual/USER_MANUAL_EN_HI.md` (with real screenshots in `docs/user-manual/screenshots/` and a Self-Check Checklist) updated for every feature.
     - **NEVER commit directly on `main`:** Always work on `feature/<kebab-case>` or `bugfix/<kebab-case>` branches first, update `docs/qa/PrathamNidhi_QA_Tracker.csv` and `MODULE_STATUS.md`, and ask for explicit user confirmation before merging/pushing to `main`.

5. **Communication**
   - Reply concisely in clear Hinglish with clickable `file://` links for referenced files.
