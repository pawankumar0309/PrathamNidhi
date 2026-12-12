# Implementation Plan: Project Scope & BRD → SRS

## Overview
This document outlines the implementation plan derived from the approved Project Scope (`01_Project_Scope_v1.0.0.md`) and BRD (`02_BRD_v1.0.0.md`), leading to the SRS (`03_SRS_v1.0.0.md`) just created. All content is bilingual (English `-EN` / Hindi `-HI`).

---

## 1. Project Scope Implementation Plan

### 1.1 Executive Summary
`PrathamNidhi` is a 100% offline-first, smart and fast Voice AI business accounting system for Indian businesses (street stalls to wholesale mandi traders). Key guarantees:
- **Zero Data Tracking and Zero External Data Leakage** ("Your Data Stays Only With You")
- **100% Offline operation** without internet or electricity interruptions
- **Regional Indian dialect support** (Hinglish, Hindi, Marwari, MP, Chhattisgarhi)
- **Hardware-bound anti-ransomware vault** (`\.hdbx`) with anti-ransomware ACL lock
- **Staff back-date prevention** and unauthorized app uninstallation blocking

### 1.2 Scope Sections & Delivery Order

| Section | Focus | BR Mapping | Status |
| :--- | :--- | :--- | :--- |
| **Part A: INSCOPE-EN Section A** | Staff Security (Onboarding, Roles, Offboarding) | BR-01 → BR-12 | ✅ SRS Complete |
| **Part A: INSCOPE-EN Section B** | Voice Engine & Smart Entry Workflows | BR-11 → BR-22 | ✅ SRS Complete |
| **Part A: INSCOPE-EN Section C** | Offline Resilience & Smart Data Sync | BR-21 → BR-32 | ✅ SRS Complete |
| **Part A: INSCOPE-EN Section D** | Owner Analytics | BR-23 → BR-32 | ✅ SRS Complete |
| **Part A: INSCOPE-EN Section E** | Vault Security | BR-01, BR-06, BR-07 → BR-08, plus new BRs for anti-ransomware, black-box packaging, recovery key per C-014, audit logs | ✅ SRS Complete |
| **Part B: INSCOPE-HI** | Hindi mirror of all above | BR-01 → BR-32 (hi translations) | ✅ SRS Complete |
| **Tagline & Zero Data Tracking** | Branding, privacy clauses | BR-01, BR-31, BR-32 (privacy) | ✅ SRS Complete |

### 1.4 Tech Stack & Architecture (per C-001)

**Hybrid Multi-Device Architecture** (C-001):
- **Windows Desktop App** = Owner Primary Vault hosting `.hdbx` with SYSTEM-level ACL protection, full financial reports, backup management, and PDF/print generation
- **Android Mobile App** = Dual-Mode (Owner Mode: allows owner to monitor live shop data remotely and perform voice/manual entries themselves when staff is absent; Staff Mode: Restricted shop-floor mode locked via Android Device Admin (kiosk/restricted permissions) for voice/manual billing entries only—no access to master profits or vault settings)
- Owner can start 100% on Android Mobile without a PC; initialize `.hdbx` vault, auto-download `Recovery_Key.txt`, USB-OTG/local backups, Bluetooth ESC/POS + A4 PDF printing, pair Staff Android devices with Device Admin lock
- Anytime later, install Windows `.exe` app on a laptop/PC, pair via QR/code + Master PIN, auto-sync full historical + live vault data so both Android Owner Mode and Windows .exe stay mirrored and usable simultaneously (with Windows SYSTEM-level ACL protection on PC)

**Priority order**: C-001 (Tech Stack) and C-004 (Sync Architecture) are foundational — all downstream decisions depend on these being implemented first.
- **Onboarding & Staff Security:** Owner PIN, role isolation, Android Device Admin locks, staff offboarding with crypto-wipe per C-012
- **Voice Engine:** Offline VAD, shop-specific vocabulary, 3-in-1 entry (Sale/Purchase/Expense), no forced item-wise rates per C-007, dynamic live rates
- **Day-Lock & Audit:** Auto-midnight day-lock, back-date prevention, traceable adjustments via current-date entries only per C-007
- **Offline Sync:** `.hdbx` recording during power cuts, drive-by Bluetooth/Wi-Fi Direct sync per C-004, USB Admin Force-Pull, date-wise delta export/import (`Part 1, Part 2`) per C-004, E2EE P2P Tunnel per C-004
- **Business Analytics:** Live Galla (Cash-in-Hand), Net Profit, MoM/YoY comparison, flexible accounting year (1 Apr–31 Mar default, 1 Jan–31 Dec, Custom/Diwali) per C-009
- **Vault Security:** Zero exposed `.mdf`/`.db` files, anti-ransomware/extension-lock shield per C-006, black-box packaging, Zero Data Tracking per C-001, Recovery_Key.txt per C-014

### 1.5 Out-of-Scope (Explicitly Excluded)
- Cloud/internet database hosting or remote web portal access
- Automated WhatsApp, SMS, or Email payment reminders
- GST return filing (`GSTR-1/2B/3B`) and E-Way Bill generation
- Online payment gateway or UPI QR auto-reconciliation
- Customer credit limit enforcement or billing blocks

### 1.6 Backup & Recovery (per C-003)
- **Encrypted USB / Pen-Drive Export + 7-Day Nudge**: Owner can export an encrypted full vault backup to a local USB/Pen-Drive on demand or schedule, and restore from it on a new PC if hardware fails.
- Show an in-app backup reminder if no backup has been taken in 7 days.
- Recovery_Key.txt auto-saved per C-014.
- Recovery mechanism: Immediate at vault initialization regardless of platform (Android Owner Mode Downloads folder OR Windows PC Desktop/Documents).

### 1.7 Sync Architecture (per C-004)
- **Offline-First Core + Direct E2EE P2P Tunnel**: Zero cloud/server storage.
- In-shop syncs locally via Wi-Fi Hotspot / Wi-Fi Direct / Bluetooth with zero internet usage.
- Outside-shop: Direct End-to-End Encrypted (E2EE) Peer-to-Peer (P2P) Tunnel (WebRTC / Tailscale-style encrypted mesh) directly between the shop's primary device and the Owner's mobile over mobile data/Wi-Fi.
- Zero data is ever stored on or routed through any company/third-party cloud server.
- Queues changes locally if internet drops and auto-syncs when reconnected.
- Direct Local IPC (Named Pipes on Desktop, Android Binder/LocalSocket on Mobile) so there are zero open localhost HTTP ports or network attack surfaces.

### 1.8 API Architecture (per C-005)
- Replace all REST HTTP endpoints with **Local IPC** (Windows Named Pipes on Desktop, Android Binder/LocalSocket on Mobile) so there are zero open localhost HTTP ports or network attack surfaces.
- Device-to-device data transfer is handled exclusively by a separate **E2EE P2P Sync Engine** for paired devices only.

### 1.9 Recovery Key (per C-014)
- **Auto-Downloaded Recovery_Key.txt File — Immediate at Vault Init**: Recovery_Key.txt (24-word recovery phrase/key) is automatically generated and saved to the device's default download location immediately when the `.hdbx` vault is first initialized—whether on Android Owner Mode (Downloads folder) or Windows PC (Desktop/Documents folder).
- Clear security prompt advises Owner to move this file to a secure USB/Pen-Drive immediately.
- Both paths are equivalent and 100% offline; no deferral until Windows pairing.

### 1.11 Smart Auto-Learn (per C-007)
- **Zero-Friction Smart Auto-Learn (No Strict Stock Blocking in v1.0)**: Dynamic live rate entry (no fixed prices — kirana and mandi prices fluctuate daily).
- Smart item/unit/rate-history auto-learn: The system automatically learns item names, regional aliases (Hindi/Hinglish), standard units (kg, quintal, liter, packet, piece), and recent price trends to speed up voice recognition and auto-complete—without forcing rigid fixed prices.
- **Zero-Friction Stock & v2.0 Reporting**: Do not enforce strict stock-in/stock-out deductions or low-stock blockers in v1.0. Instead, cleanly store all purchase and sale item records in the database so that in v2.0, we can directly generate smart item-wise sales, purchase, and trend reports from this historical data.

### 1.12 Print Format (per C-008)
- **Thermal Receipt (58mm/80mm) + A4 PDF**: Support both Thermal Receipt (58mm/80mm) for fast counter bills and Standard A4 PDF for wholesale/mandi invoices and ledger reports.

### 1.13 Data Model (per C-006)
- **Complete 10-Table .hdbx Schema** inside encrypted vault: `Users`, `Devices`, `Customers` (with `UdhaarBalance`), `Suppliers`, `Items`, `RateHistory` (last 10 transactions per item), `Transactions`, `TransactionItems`, `AuditLogs`, `SyncQueue` (exponential backoff retry + deterministic timestamp & device ID ordering).
- Full bilingual (EN/HI) support across all tables and fields.
- No `Stock` table — this is by design for v1.0 (clean item records for v2.0 smart reports).

### 1.14 Bilingual & RTM (per C-009)
- All specifications documented in English (-EN) and Hindi (-HI) with full parallel content (not just Hindi requirement text copied from BRD).
- RTM covers all Scope Sections A-E (Staff Security, Voice & Entry, Offline Sync, Owner Analytics, Vault Security) with 1:1 BR mapping.
- Fix all audit contradictions, typos (BrathamaNidhi → PrathamNidhi), RTM coverage gaps, and offline error states.
- 100% bilingual enforcement: QA checklist (AUD-04) explicitly verifies this.

### 1.15 Error States (per C-011)
- **Clear Offline-Friendly Error States**: Defined error states across all workflows: `NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`.
- Each workflow has specified offline behavior and user-visible error messages.
- Error state handling must be consistent across all workflows (WF-01→WF-07).

### 1.16 Role Definitions (per C-012)
- **Owner**: master PIN, vault management, backup, print, pairing
- **Staff/Munim**: kiosk/restricted via Device Admin: voice/manual billing only, no profit dashboards, no vault settings, no audit logs
- Optional voiceprint verification with PIN fallback
- Role isolation enforced at field level in `.hdbx` — staff queries exclude rate fields

### 1.10 Single Shop per v1.0 (per C-015)
- Each installation manages one shop/vault in v1.0 (supporting multiple staff devices + owner mobile/desktop).
- Multi-shop consolidated reporting deferred to v2.0.

---

## 2. BRD Implementation Plan

### 2.1 Business Requirements Mapping
The BRD contains 32 requirements (BR-01 to BR-32) mapped 1:1 to Project Scope sections. Implementation order follows BRD structure:

**Phase 1: Onboarding & Staff Security (BR-01 to BR-12)**
- Owner Master PIN mandatory flow
- Shop profile setup with locale EN/HI
- Staff/Munim account creation with role isolation
- Owner device-pairing approval
- Optional voiceprint verification
- Strict role isolation hiding purchase rates per C-012
- Android Device Admin lock (Uninstall + Clear Data block per C-001)
- Staff deactivation with mandatory handover sync + auto-logout + crypto-wipe per C-012

**Phase 2: Voice Engine & Smart Entry (BR-11 to BR-22)**
- Single-tap mic with offline VAD per C-007
- Shop-specific custom vocabulary learning per C-012
- 3-in-1 entry: Sale, Purchase, Expense per C-007
- Purchase entry without forcing item-wise rate per C-007
- Galla Cash In/Out tracking (no credit limit blocking) per C-007
- Auto-Midnight Day-Lock at 11:59 PM default per C-007
- Back-date prevention: only current date entries editable per C-007
- Traceable adjustments via current-date entries only per C-007
- Soft-delete (IsActive = 0) preserved in audit logs per C-007
- Past dates auto-lock at midnight even when Owner away per C-007

**Phase 3: Offline Resilience, Sync & Analytics (BR-21 to BR-32)**
- Uninterrupted local `.hdbx` recording during power cuts per C-004
- Offline sync time-lock on staff devices per C-004
- Un-synced time-gap indicator on Owner's dashboard per C-004
- Opportunistic drive-by Bluetooth/Wi-Fi Direct sync (1–2 sec) per C-004
- End-to-end encrypted peer transfer over mobile internet per C-005
- USB Admin Force-Pull without requiring staff PIN per C-004
- Date-wise incremental delta export/import (`Part 1, Part 2`) per C-004
- Import range audit logs with timestamps per C-004
- Live Galla, Net Profit, MoM/YoY comparison per C-009
- Flexible accounting year (1 Apr–31 Mar default, 1 Jan–31 Dec, Custom/Diwali) per C-009
- Error states: NO_CONNECTIVITY, SYNC_FAILED, CONFLICT_DETECTED, VAULT_LOCKED, PIN_FAILED, CLOCK_TAMPERING, BACKUP_PENDING per C-011
- Bilingual parity (English + Hindi) across all UI and technical specs per C-009

### 2.2 User Workflows (WF-01 to WF-07)
Each workflow maps to one or more BRs and has acceptance criteria in the SRS:

| Workflow | BRs Covered | Key Steps |
| :--- | :--- | :--- |
| **WF-01: New Shop Onboarding** | BR-01 to BR-05 | Download → set profile → set PIN → pair staff → first entry → save → auto-lock per C-012 |
| **WF-02: Daily Sale Entry** | BR-11 to BR-15 | Mic → AI parse → preview → Direct Save → ledger updates → galla cash-in per C-007 |
| **WF-03: Daily Purchase Entry** | BR-13, BR-14 | Mic → AI parse → no forced rates → save → ledger updates (rate hidden from staff per BR-06) |
| **WF-04: Staff Offboarding** | BR-09, BR-10 | Owner deactivates → mandatory handover sync → instant auto-logout → crypto-wipe per C-012 → Device Admin lock |
| **WF-05: Offline Power-Cut Scenario** | BR-21 | Power cuts → local `.hdbx` mode → all entries continue → pending indicator → auto-sync on restore (P2P tunnel) per C-004 |
| **WF-06: Drive-By Sync** | BR-24, BR-25 | Bluetooth/Wi-Fi Direct auto-trigger (1–2 sec) → E2EE P2P tunnel merge → audit logs → "in sync" per C-004 |
| **WF-07: Adjustment Entry (Past-date correction)** | BR-17, BR-18 | Staff edit blocked → only current-date adjustment allowed → links to original bill → soft-delete → midnight auto-lock per C-007 |

### 2.3 Acceptance Criteria (per BR)
Each BR-01 to BR-32 must satisfy:
- (a) Feature functional in English interface
- (b) Hindi translation verified by bilingual reviewer
- (c) Audit sign-off obtained (AUD-01 to AUD-08 coverage)
- (d) RTM entry updated (Scope Section ↔ BR ↔ SRS section)
- (e) Performance benchmarks met (sub-second reporting, offline functionality)
- (f) Zero data tracking verified (no external telemetry)
- (g) Offline functionality verified (no network required)
- (h) Error states handled per C-011 spec (NO_CONNECTIVITY, SYNC_FAILED, CONFLICT_DETECTED, VAULT_LOCKED, PIN_FAILED, CLOCK_TAMPERING, BACKUP_PENDING)
- (i) Bilingual parity confirmed (English + Hindi) per C-009

### 2.4 Traceability Matrix (RTM)
**Scope ↔ BRD ↔ SRS Mapping** (1:1 coverage, 100%)

| Scope Section | Mapped BRs | Direction |
| :--- | :--- | :--- |
| **Part A: INSCOPE-EN Section A** (Staff Security) | BR-01 → BR-12 | 1:1 |
| **Part A: INSCOPE-EN Section B** (Voice & Entry) | BR-11 → BR-22 | 1:1 |
| **Part A: INSCOPE-EN Section C** (Offline Sync) | BR-21 → BR-32 | 1:1 |
| **Part A: INSCOPE-EN Section D** (Owner Analytics) | BR-23 → BR-32 | 1:1 |
| **Part A: INSCOPE-EN Section E** (Vault Security) | BR-01, BR-06, BR-07 → BR-08, plus new BRs for anti-ransomware, black-box packaging, recovery key per C-014, audit logs | 1:1 |
| **Part B: INSCOPE-HI** (Hindi mirror) | BR-01 → BR-32 (hi translations) | 1:1 |
| **Tagline & Zero Data Tracking** | BR-01, BR-31, BR-32 (privacy clauses) | 1:1 |

**RTM Summary:**
- **Total BRs:** 32 (BR-01 to BR-32)
- **Covered from Scope:** 100% (all Scope Sec A-E mapped)
- **Traceability:** Each BR references exact Scope section (e.g., BR-07 → Sec 3.A.7 Android Device Admin)
- **Out-of-Scope items** explicitly not mapped (Cloud, WhatsApp, GST, UPI, credit blocks)

### 2.5 Sign-Off Block (BRD)
- **Business Analyst:** BA Lead — `APPROVED-BA-PrathamNidhi-BRD-v1.0.0`
- **Technical Lead:** System Architect — `APPROVED-TL-PrathamNidhi-BRD-v1.0.0`
- **Product Owner:** Shop Sponsor — `APPROVED-PO-PrathamNidhi-BRD-v1.0.0`

---

## 3. SRS Implementation Plan (Just Completed)

### 3.1 SRS Document Structure
The SRS (`03_SRS_v1.0.0.md`) provides technical specifications for all 32 BRs, organized into:
- **Section 2:** Functional specifications by BR category (2.1–2.3)
- **Section 3:** Non-functional requirements (offline-first, security, performance, regional languages, compliance)
- **Section 4:** Interface specifications (UI, APIs, file formats)
- **Section 5:** Acceptance criteria per BR
- **Section 6:** Traceability matrix (RTM) linking Scope ↔ BRD ↔ SRS
- **Section 7:** Sign-off block

### 3.2 SRS Key Features
- **100% bilingual** (EN/HI) technical specifications
- **Each BR has technical spec** with PIN validation, API endpoints, encryption details
- **Performance benchmarks** defined (sub-second reporting, offline functionality, sync times)
- **Security requirements** aligned with Scope's vault and anti-ransomware guarantees
- **Change Register** documenting all C-001→C-015 changes per C-015

### 3.3 Next Steps After SRS
1. **Step 4: Architecture & DB** (`04_Architecture_DB_v1.0.0.md`) — System architecture, `.hdbx` vault design, database schema (offline-optimized)
2. **Step 5: QA & UAT** (`05_Test_Cases_UAT_v1.0.0.md`) — Test cases for all 32 BRs, bilingual test scripts, acceptance testing
3. **Implementation** — Developers begin coding based on SRS technical specs
4. **QA Testing** — QA team validates against acceptance criteria
5. **Final Sign-Off** — All three audit checklists complete, documents locked v1.0.0 per C-010

### 3.4 Version Control & Audit Status
| File | Current Version | Status | Next Action |
| :--- | :--- | :--- | :--- |
| `01_Project_Scope_v1.0.0.md` | v1.0.0 | LOCKED / APPROVED | No change (audit-ready baseline) |
| `02_BRD_v1.0.0.md` | v1.0.0 | **APPROVED** | BRD signed off, move to Step 3 |
| `03_SRS_v1.0.0.md` | v1.0.0 | **v1.0.0 Complete (pending final review per C-001→C-015)** | Review → Step 4 initiation |
| `04_Architecture_DB_v1.0.0.md` | v0.0.0 | Not Started | Start after SRS review |
| `05_Test_Cases_UAT_v1.0.0.md` | v0.0.0 | Not Started | Start after Architecture |

**Change Register (C-001→C-015) applied to Implementation Plan:**
- C-001: Tech Stack & Architecture — Hybrid Multi-Device Architecture documented
- C-002: Primary Vault & Onboarding — Mobile-first onboarding, Windows pairing anytime
- C-003: Backup & Recovery Strategy — Encrypted USB + 7-day nudge
- C-004: Sync Architecture — Offline-First Core + Direct E2EE P2P Tunnel
- C-005: API Architecture — Local IPC + E2EE P2P Sync Engine (no REST HTTP)
- C-006: Data Model & .hdbx Schema — Complete 10-Table schema, no Stock table
- C-007: Smart Auto-Learn / Inventory — Zero-Friction, no strict stock blocking
- C-008: Print & Invoice Format — Thermal (58mm/80mm) + A4 PDF
- C-009: Bilingual & RTM Coverage — Full bilingual, 100% RTM coverage
- C-010: Version & Status Consistency — Consistent Baseline v1.0.0
- C-011: Error Handling & Conflict Resolution — 7 defined offline error states
- C-012: User Roles & Permissions — Owner/Staff full role definitions
- C-012a: User Workflows (WF-01 to WF-07) Updated — All workflows reflect decisions
- C-013: Multi-Shop Support — Single shop per installation (v1.0)
- C-014: PIN Recovery Mechanism — Auto-downloaded Recovery_Key.txt at vault init
- C-015: Change Log / Audit Trail — Change Register complete

---
**Plan generated from:** `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `00_Project_Audit_Tracker_v1.0.0.md`, `00_Audit_and_Change_Plan_v1.0.1.md`
**Effective Date:** 27-Nov-2026
**Baseline:** `PrathamNidhi` v1.0.0 (APPROVED/LOCKED)