# 00_Audit_and_Change_Plan_v1.0.1.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Document ID:** `PrathamNidhi-DOC-00-AUDIT-PLAN`  
**Version:** `v1.0.1 (Audit + Change Plan)`  
**Effective Date:** 27-Nov-2026  
**Baseline Audited:** `01_Project_Scope_v1.0.0.md` + `00_Project_Audit_Tracker_v1.0.0.md`

---

## 1. Audit Summary (Step 1 — Project Scope)

Audit conducted on both baseline documents. Result: **PASS — no blocking defects**.

| Check | Result | Notes |
| :--- | :--- | :--- |
| Brand name consistency (`PrathamNidhi`, no abbreviations) | PASS | Consistent across both files |
| Bilingual parity (EN/HI) | PASS | Part A & Part B mirror each other |
| AS-IS / TO-BE / In-Scope / Out-of-Scope separation | PASS | Clear in both languages |
| Zero Data Tracking clause | PASS | Tagline, overview, Sec 2 & 3.E |
| Anti-ransomware / black-box / no exposed DB | PASS | Sec 3.E |
| Auto-midnight day-lock & traceable adjustments | PASS | Sec 3.B |
| Zero-loss offboarding & drive-by sync | PASS | Sec 3.A & 3.C |
| Flexible accounting year + 5–10 yr reporting | PASS | Sec 3.D |
| Audit sign-off block populated | PASS | All 3 roles signed v1.0.0 |
| Tracker version matrix accurate | PASS | Step 1 = APPROVED/LOCKED |

**Conclusion:** `01_Project_Scope_v1.0.0.md` is locked and audit-ready. No scope changes required at this stage.

---

## 2. Change Plan (What to change next)

Scope is frozen. Work must move to **Step 2 — BRD** (Business Requirements Document). No edits to `v1.0.0` scope files.

### 2.1 Tracker updates required
- `00_Project_Audit_Tracker_v1.0.0.md` → bump to `v1.0.1`:
  - Step 2 (BRD) status: `NEXT / PENDING` → `COMPLETE / APPROVED`
  - Add change log entry `CHG-008` through `CHG-015` entries reflecting Changes C-008 through C-015 (9 new entries including C-012a for Updated Workflows)
  - Audit checklist: add `AUD-09` (BRD traceability to scope), `AUD-10` (Baseline version consistency), `AUD-11` (Bilingual parity enforcement)

### 2.2 New document to create
- **File:** `02_BRD_v1.0.0.md`
- **Doc ID:** `PrathamNidhi-DOC-02-BRD`
- **Language:** `-EN` + `-HI` (bilingual, same structure as scope)
- **Content derived from scope v1.0.0:**
  - Business goals & success metrics (from AS-IS/TO-BE)
  - Functional requirements mapped to scope Sec 3.A–E (FR-01 … FR-n)
  - Non-functional requirements (offline, security, performance, zero-tracking)
  - Stakeholders & roles (Owner, Staff/Munim)
  - Acceptance criteria per module
  - Traceability matrix → scope sections
  - Out-of-scope exclusions (carried from scope Sec 4)

### 2.3 Downstream (updated)
- Step 3: SRS (`03_SRS_v1.0.0.md`) — **Complete** (v1.0.0 created 27-Nov-2026)
- Step 4: Architecture & DB (`04_Architecture_DB_v1.0.0.md`) — Start next
- Step 5: QA & UAT (`05_Test_Cases_UAT_v1.0.0.md`) — Start after Architecture

### 2.4 Change Log Addition
- `CHG-007` — SRS creation from BRD, BR-01 to BR-10 technical specs initiated
- `CHG-008` through `CHG-015` — Changes C-008 through C-015 (9 new entries including C-012a for Updated Workflows)
- Tracker bumped to `v1.0.1`, Step 3 status: Complete

---

## 3. Priority Order

1. Update audit tracker to `v1.0.1` (COMPLETE/APPROVED BRD).
2. Update BRD per C-001→C-015, then unlock SRS.
3. Run audit + sign-off on BRD, then unlock SRS.
4. Create Architecture document (`04_Architecture_DB_v1.0.0.md`).
5. Run QA & UAT (`05_Test_Cases_UAT_v1.0.0.md`).

---

---

## 4. Version Control

| File | Current | Action |
| :--- | :--- | :--- |
| `01_Project_Scope_v1.0.0.md` | LOCKED | No change |
| `00_Project_Audit_Tracker_v1.0.0.md` | v1.0.0 | Bump → v1.0.1 |
| `02_BRD_v1.0.0.md` | v1.0.0 | Updated per C-001→C-015 |
| `00_Audit_and_Change_Plan_v1.0.1.md` | New | This document |
| `Implementation_Plan.md` | v1.0.0 | Updated per C-001→C-015 |
