# PrathamNidhi Workspace Rules (Auto-Loaded)

Follow these rules strictly on every task in `d:\ParthamNidhi`:

1. **Architecture & Clean Code**
   - Follow Clean Architecture layers: `domain` -> `application` -> `infrastructure` -> `presentation`.
   - Keep components and modules small: **max 150 lines** per UI screen/component file (sub-components ideally **50–120 lines**), **max 15–20 lines** per pure helper/function, and extract shared helpers instead of duplicating logic.
   - Follow [`code-guidelines-main/`](../../code-guidelines-main/README.md) and [`docs/coding-guidelines/`](../../docs/coding-guidelines/README.md) for `.NET`, database, Git branching/commit messages, and security.

2. **Bilingual Parity & Strings**
   - All user-facing UI strings must live in externalized localization files (`en` and `hi`) — never hardcode multi-language conditionals inside components.
   - Maintain English (`-EN`) and Hindi (`-HI`) parity across documentation and UI.

3. **Security, Privacy & Git Hygiene**
   - **Zero Data Tracking / 100% Offline-First:** Zero telemetry, zero analytics, zero cloud storage, and zero third-party tracking SDKs.
   - **Vault & IPC Security:** No exposed `.mdf`/`.db` files (`.hdbx` hardware-bound TDE vault only); Local IPC only (zero open localhost HTTP ports); enforce Auto-Midnight Day-Lock, field-level role isolation, and append-only audit logs.
   - **NEVER** stage, commit, or push `docs/private/`, `.env`, secrets, or `Recovery_Key.txt` test artifacts.

4. **Plan-First & Mandatory Verification Gate**
   - **Plan First & Confirm:** For every task, read `GUIDELINES.md`, `MODULE_STATUS.md`, and this rules file first, share a concise plan, and wait for user confirmation before editing code.
   - **Verify Before Done:** Run the project's linter (`--max-warnings 0`), test suite, dependency/security audit, and production build before reporting completion. Clean up any temporary test files/outputs automatically.
   - **Branch & Ask-Before-Commit:** Create a backup/feature branch when requested, and always ask for user confirmation before committing or merging to `main`.
   - Update `MODULE_STATUS.md` (and `Document/00_Project_Audit_Tracker_v1.0.0.md` for doc phases) at the end of every phase.

5. **Communication**
   - Reply concisely in clear Hinglish with clickable `file://` links for referenced files.
