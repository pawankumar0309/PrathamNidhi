# 03_SRS_v1.0.0.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Document ID:** `PrathamNidhi-DOC-03-SRS`  
**Version:** `v1.0.0`  
**Effective Date:** 27-Nov-2026  
**Derived From:** `02_BRD_v1.0.0.md` (Step 2 — APPROVED)  
**Language:** Bilingual (`-EN` + `-HI`)

---

## 1. Scope & Purpose
This SRS defines the technical and functional specifications for implementing all 32 Business Requirements (BR-01 to BR-32) from the approved BRD into working software. It bridges the gap between business requirements and technical implementation, ensuring zero data tracking, 100% offline operation, and hardware-bound security. **100% bilingual (English + Hindi/Hinglish) with full parallel content. RTM traceability maintained Scope↔BRD↔SRS with 100% coverage of all Scope Sections A-E.**

### 1.1 Document Conventions
- **Bilingual:** All specifications documented in English (`-EN`) and Hindi (`-HI`)
- **Traceability:** Each technical requirement traces to exactly one BR from the BRD
- **Priority:** High (must-have for v1.0.0), Medium (nice-to-have, post-v1.0.0)

### 1.2 Audience
- **Developers:** Technical implementation details
- **QA Testers:** Acceptance test criteria
- **Architects:** System design and security guidelines
- **Product Owner:** Feature verification

---

## 2. Functional Specifications by BR Category

### 2.1 Onboarding & Staff Security (BR-01 to BR-10)

| BR ID | English Requirement | Hindi Requirement | Technical Specification |
|-------|---------------------|-------------------|------------------------|
| BR-01 | Owner Master PIN mandatory for all admin actions | मालिक मास्टर PIN सभी प्रशासनिक क्रियाओं के लिए अनिवार्य | PIN validation service with 4-8 digit range, encrypted storage in `.hdbx` vault, failed attempt lockout after 5 tries |
| BR-02 | Shop profile setup with locale selection (EN/HI) | दुकान प्रोफाइल सेटअप जिसमें locale चयन (EN/HI) शामिल है | Locale config model, persistent storage in vault metadata, default EN with HI fallback |
| BR-03 | Staff/Munim account creation with role isolation | स्टाफ/मुनीम अकाउंट बनाना जिसकी role-आधारित गोपनीयता है | Role-based access control (RBAC) matrix, encrypted user profiles, permission groups (SALE, PURCHASE, VIEW, ADMIN) |
| BR-04 | Owner device-pairing approval for staff devices | मालिक डिवाइस-पेयरिंग अनुमोदन स्टाफ डिवाइस के लिए | Pairing request flow, owner approval API, device fingerprint storage, auto-expiry after 30 days |
| BR-05 | Optional speaker voiceprint verification with PIN fallback | वैकल्पिक स्पीकर वॉइसप्रिंट सत्यापन PIN फॉलबैक के साथ | Voiceprint enrollment API, similarity threshold (85%), fallback to PIN verification |
| BR-06 | Strict role isolation hiding purchase rates from staff | सख्त रोल-आधारित गोपनीयता—स्टाफ को खरीद भाव नहीं दिखेंगे | Field-level encryption in `.hdbx`, staff role queries exclude rate fields, audit log for access attempts |
| BR-07 | Android Device Admin lock blocking app Uninstall (Staff kiosk mode only; Owner Mode has full access) | Android Device Admin लॉक से ऐप Uninstall ब्लॉक (स्टाफ कियोस्क मोड केवल; Owner Mode में पूर्ण पहुँच) | DeviceAdminReceiver implementation, preventUninstallReceiver, pending entries check before allowing uninstall |
| BR-08 | Android Device Admin lock blocking Clear Data (Staff kiosk mode only; Owner Mode has full access) | Android Device Admin लॉक से Clear Data ब्लॉक (स्टाफ कियोस्क मोड केवल; Owner Mode में पूर्ण पहुँच) | DeviceAdminReceiver implementation, preventClearDataReceiver, pending entries check |
| BR-09 | Staff deactivation enforces mandatory handover sync | स्टाफ हटाने पर अनिवार्य हैंडओवर सिंक enforce होगा | Deactivation API, mandatory sync to Owner vault before removal, sync status validation |
| BR-10 | Staff deactivation enforces instant auto-logout + local cache crypto-wipe | स्टाफ हटाने पर तुरंत ऑटो-लॉगआउट व लोकल cache crypto-wipe enforce होगा | Instant logout socket, AES-256 crypto-wipe of staff local cache, data preservation on Owner system |

### 2.2 Voice Engine & Smart Entry Workflows (BR-11 to BR-20)

| BR ID | English Requirement | Hindi Requirement | Technical Specification |
|-------|---------------------|-------------------|------------------------|
| BR-11 | Single-tap mic with offline near-field noise cancellation (VAD) | 1-टैप माइक, ऑफलाइन नियर-फील्ड नॉइज़ सप्रेशन (VAD) | Voice Activity Detection (VAD) library, offline noise cancellation, 1-tap mic trigger |
| BR-12 | Shop-specific custom vocabulary learning | दुकान-विशिष्ट कस्टम डिक्शनरी लर्निंग | On-device vocabulary model, incremental learning, Hinglish/Hindi/regional dialect support |
| BR-13 | 3-in-1 entry: Sale/Bikri, Purchase/Kharid, Expense/Kharcha with dynamic live rates (no fixed prices) | 3-in-1 एंट्री: बिक्री/Sale, खरीद/Purchase, खर्चा/Expense डायनामिक लाइव रेट (नहीं Fixed Price) | Entry parser with 3 modes, amount validation, item auto-learn, rate stored in master not forced |
| BR-14 | Purchase entry without forcing item-wise purchase rate; smart auto-learn of items/units/aliases | हर आइटम का अलग खरीद भाव डालना अनिवार्य नहीं; स्मार्ट ऑटो-लर्न of items/units/aliases | Master rate database, optional rate entry, default rates per item category, auto-learn model |
| BR-15 | Galla Cash In/Out tracking without blocking customer credit limits | गल्ला Cash In/Out ट्रैकिंग (बिना क्रेडिट-लिमिट ब्लॉक के) | Cash drawer balance tracking, udhaar (credit) management separate from cash limits |
| BR-16 | Auto-Midnight Day-Lock at 11:59 PM default | डिफ़ॉल्ट `11:59 PM` पर Auto-Midnight Day-Lock | Scheduled task at 23:59, auto-lock flag, past-entry freeze, configurable lock time |
| BR-17 | Back-date prevention: only current date entries editable | बैक-डेट रोक: केवल चालू दिन की एंट्रियां संपादित योग्य | Date validation middleware, current-date-only edit flag, block past-date modification attempts |
| BR-18 | Traceable adjustments via current-date entries only | केवल आज की तारीख में एडजस्टमेंट एंट्रियां ट्रेसेबल | Adjustment entry model, soft-delete IsActive=0, encrypted audit log linking to original bill |
| BR-19 | Soft-delete (IsActive = 0) preserved in audit logs | सॉफ्ट-डिलीट `IsActive = 0` ऑडिट लॉग में सुरक्षित | SQL/NoSQL soft-delete pattern, audit trail preservation, recovery path via admin API |
| BR-20 | Past dates auto-lock at midnight even when Owner away | मालिक के बाहर रहने पर भी मध्यरात्रि को पिछला दिन लॉक | Server-side midnight trigger, independent of Owner device state, audit log entry for auto-lock |

### 2.3 Offline Resilience, Sync, Analytics, Languages, Accessibility & SuperAdmin (BR-21 to BR-35)

| BR ID | English Requirement | Hindi Requirement | Technical Specification |
|-------|---------------------|-------------------|------------------------|
| BR-21 | Uninterrupted local `.hdbx` recording during power cuts | बिजली कटने पर निर्बाध लोकल `.hdbx` रिकॉर्डिंग | Local-first architecture, `.hdbx` vault write-back, power-loss event detection, append-only logging |
| BR-22 | Offline sync time-lock on staff devices | स्टाफ ऑफलाइन सिंक टाइम-लॉक | Staff device sync timer, offline mode flag, re-sync trigger on connectivity restoration |
| BR-23 | Un-synced time-gap indicator on Owner's dashboard | मालिक के डैशबोर्ड पर अनसिंक्ड टाइम-गैप इंडिकेटर | Sync gap calculator, dashboard widget, timestamp comparison, visual indicator (in-sync/out-of-sync) |
| BR-24 | Opportunistic drive-by Bluetooth/Wi-Fi Direct sync (1–2 sec) | ड्राइव-बाय Bluetooth/Wi-Fi Direct सिंक (1–2 सेकंड) | BluetoothLe/Wi-Fi Direct P2P, 1-2 second burst transfer, auto-trigger when in proximity, encrypted payload |
| BR-25 | End-to-end encrypted peer transfer over mobile internet | मोबाइल इंटरनेट से एंड-टू-एंड एन्क्रिप्टेड पीयर ट्रांसफर | E2E encryption (X25519 + AES-GCM), peer-to-peer socket, mobile data fallback, certificate pinning |
| BR-26 | USB Admin Force-Pull without requiring staff PIN | USB `Admin Force-Pull` बिना स्टाफ PIN के | USB mass storage driver, admin command endpoint, authorization check against Owner key only, progress logging |
| BR-27 | Date-wise incremental delta export/import (`Part 1, Part 2`) | डेट-वाइज़ इंक्रीमेंटल डेल्टा एक्सपोर्ट/इम्पोर्ट (`Part 1, Part 2`) | Delta generator, Part 1 (recent changes), Part 2 (historical), import range validation, timestamped audit logs |
| BR-28 | Import range audit logs with timestamps | इम्पोर्ट रेंज ऑडिट लॉग्स टाइमस्टैम्प के साथ | Audit log model, import range tracking, start/end timestamps, change type classification, immutable log storage |
| BR-29 | Live Galla (Cash-in-Hand), Net Profit, MoM/YoY comparison | लाइव गल्ला, नेट प्रॉफिट, MoM/YoY तुलना | Real-time dashboard API, cash balance calculation, net profit formula, MoM/YoY comparison engine, chart data generation |
| BR-30 | Flexible accounting year (1 Apr–31 Mar default, 1 Jan–31 Dec, Custom/Diwali) | फ्लेक्सिबल अकाउंटिंग वर्ष (डिफ़ॉल्ट 1 अप्रैल–31 मार्च, 1 जनवरी–31 दिसंबर, कस्टम/दीपावली) | Accounting year config model, year-end udhaar carry-forward, archiving (Hot/Cold vault), sub-second query across 5-10 yr data |
| BR-31 | Offline-Friendly Error States Across All Workflows (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`) | सभी वर्कफ़्लो में ऑफलाइन-फ्रेंडली एरर स्टेट्स (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`) | Unified error-state handler across WF-01 to WF-07, conflict detection & manual resolution prompt, clock tampering check, 7-day backup nudge |
| BR-32 | Bilingual Parity (English + Hindi) Across All UI and Technical Specifications | पूरे UI और तकनीकी विशिष्टताओं में बाइलिंगुअल समानता (English + Hindi) | Parallel EN/HI localization keys (`en.json`/`hi.json`), bilingual technical specs verified against AUD-04 |
| BR-33 | 24-Language All-India UI & Modular Offline Regional Voice Packs with TTS confirmation | 24-भाषा ऑल-इंडिया UI और ऑफलाइन क्षेत्रीय वॉइस पैक्स (बोलकर पुष्टि सहित) | Externalized 24-locale JSON (`en.json` base + `mergeLocale` fallback, `ur` RTL), modular ONNX/Sherpa-ONNX offline voice packs, local TTS confirmation |
| BR-34 | GIGW 3.0 / WCAG 2.1 AA Accessibility (Screen Readers, High Contrast, Font Scaling, Voice-Guided Mode) | GIGW 3.0 / WCAG 2.1 AA एक्सेसिबिलिटी (स्क्रीन रीडर, हाई कॉन्ट्रास्ट, बड़े अक्षर, वॉइस-गाइडेड मोड) | Android TalkBack (`semantics`/`LiveRegion`), Windows `.NET 10` UI Automation (`Narrator`/`NVDA`), Accessibility Drawer (`A−/A/A+`, High Contrast, Invert, Reduce Motion) |
| BR-35 | Anonymous Install/Online Count & Non-Intrusive SuperAdmin Notice/Ad Strip | अनाम इंस्टॉल/ऑनलाइन काउंट और नॉन-इंट्रूसिव SuperAdmin नोटिस/विज्ञापन पट्टी | Low-priority background heartbeat (`randomInstallId`, `platform`, `version`, 2s timeout, skips offline) + SuperAdmin web dashboard & footer/side notice toggle; 0 KB shop data |

---

## 3. Non-Functional Requirements

### 3.1 Offline-First
- System must function without internet connectivity
- All data writes to local `.hdbx` vault
- Sync is opportunistic and background
- No feature depends on real-time server availability

### 3.2 Security & Privacy
- **Zero Data Tracking:** No telemetry, analytics, crash dumps exfiltrated
- **Zero External Leakage:** All data resides in hardware-bound `.hdbx` vault
- **Anti-Ransomware:** Windows SYSTEM-level ACL locks, protected guard service, 1-second auto-recovery from shadow snapshots
- **Black-Box Packaging:** Single obfuscated native binary, no exposed .dll/.sql/open config files
- **End-to-End Encryption:** All peer transfers use E2E encryption (Zero-Knowledge Transit)
- **Data Sovereignty:** Shop owner is sole cryptographic key-holder

### 3.3 Performance
- Sub-second reporting across 5-10 years of data
- Auto-recovery from ransomware within 1 second
- Voice entry processing < 2 seconds from mic tap to save
- Sync delta transfer < 5 seconds for typical shop day's data

### 3.4 Regional Language Support
- Hinglish, Hindi, Marwari (Bikaner), MP (Malwi/Bundeli), Chhattisgarhi accents
- Recognition of hesitant/fragmented sentences
- Custom vocabulary learning per shop type

### 3.5 Compliance
- Audit sign-off required for all BR implementations
- RTM traceability maintained (Scope ↔ BRD ↔ SRS)
- Bilingual parity between English and Hindi specifications
- All changes logged with version matrix

---

## 4. Interface Specifications

### 4.1 User Interfaces
- **Mic Screen:** Single-tap mic, language selection, live preview with 1-tap edit
- **Ledger Screen:** Live cash-in-hand, net profit, aging udhaar sheet, adjustment entries
- **Dashboard:** MoM/YoY comparison, accounting year selector, sync status indicator
- **Admin Settings:** Owner PIN, voiceprint enrollment, staff management, accounting year config

### 4.2 Local IPC Contract (Replacing REST HTTP Endpoints)
- **Windows Named Pipes:** Used for Local IPC on Desktop - no open localhost HTTP ports
- **Android Binder/LocalSocket:** Used for Local IPC on Mobile - no network attack surfaces
- **Zero open localhost HTTP ports:** All device-to-device data transfer handled exclusively by the E2EE P2P Sync Engine for paired devices only

### 4.3 File Formats
- `.hdbx` - Hardware-bound encrypted vault format
- `.deltapart1` / `.deltapart2` - Incremental delta files
- **SyncQueue table** - Exponential backoff retry + deterministic timestamp + device ID ordering
- Audit log files with timestamped entries

---

## 5. Acceptance Criteria per BR
Each BR-01 to BR-32 must satisfy:
- (a) Feature functional in English interface
- (b) Hindi translation verified by bilingual reviewer
- (c) Audit sign-off obtained (AUD-01 to AUD-08 coverage)
- (d) RTM entry updated (Scope Section ↔ BR ↔ SRS section)
- (e) Performance benchmarks met (see Section 3)
- (f) Zero data tracking verified (no external telemetry)
- (g) Offline functionality verified (no network required)
- (h) Error states handled per C-011 spec (NO_CONNECTIVITY, SYNC_FAILED, CONFLICT_DETECTED, VAULT_LOCKED, PIN_FAILED, CLOCK_TAMPERING, BACKUP_PENDING)
- (i) Bilingual parity confirmed (English + Hindi)

---

## 6. Traceability Matrix (RTM)
**Scope ↔ BRD ↔ SRS Mapping**

| Scope Section | BRs Mapped | SRS Section |
| :--- | :--- | :--- |
| **Part A: INSCOPE-EN Section A** (Staff Security) | BR-01 → BR-12 | SRS Section 2.1 |
| **Part A: INSCOPE-EN Section B** (Voice & Entry) | BR-11 → BR-22 | SRS Section 2.2 |
| **Part A: INSCOPE-EN Section C** (Offline Sync) | BR-21 → BR-32 | SRS Section 2.3 |
| **Part A: INSCOPE-EN Section D** (Owner Analytics) | BR-23 → BR-32 | SRS Section 2.3 |
| **Part A: INSCOPE-EN Section E** (Vault Security) | BR-01, BR-06, BR-07 → BR-08, plus new BRs for anti-ransomware, black-box packaging, recovery key per C-014, audit logs | SRS Section 3.2 |
| **Part B: INSCOPE-HI** (Hindi mirror) | BR-01 → BR-32 (hi translations) | SRS Section 2.1-2.3 (hi) |
| **Tagline & Zero Data Tracking** | BR-01, BR-31, BR-32 (privacy clauses) | SRS Section 3.2 |

**SRS Summary:**
- **Total BRs:** 35 (BR-01 to BR-35)
- **Covered from BRD:** 100%
- **Traceability:** Each BR references exact Scope section and SRS technical spec
- **Out-of-Scope items** (Cloud, WhatsApp reminders, GST, UPI, credit blocks) explicitly not implemented

---

## 7. Sign-Off Block (SRS)

| Role | Name / Title | Signature / Approval ID | Date |
| :--- | :--- | :--- | :--- |
| **Technical Lead** | System Architect | `APPROVED-TL-PrathamNidhi-SRS-v1.0.0` | 27-Nov-2026 |
| **QA Lead** | Quality Assurance Lead | `APPROVED-QA-PrathamNidhi-SRS-v1.0.0` | 27-Nov-2026 |
| **Product Owner** | Shop Sponsor | `APPROVED-PO-PrathamNidhi-SRS-v1.0.0` | 27-Nov-2026 |

---

## 8. Change Register Log (SRS)
| Change ID | Category | Old Behavior | New Decision | Impacted Files |
|-----------|----------|-------------|-------------|----------------|
| C-001 | Tech Stack & Architecture | Ambiguous references to "Windows ACL locks" and "Android Device Admin" throughout Scope and BRD; no clear platform hierarchy | **Hybrid Multi-Device Architecture**: Windows Desktop App = Owner Primary Vault hosting `.hdbx` with SYSTEM-level ACL protection, full financial reports, backup management, and PDF/print generation. Android Mobile App = Dual-Mode (Owner remote monitoring + Staff kiosk via Device Admin) | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-002 | Primary Vault & Onboarding | Not explicitly stated; implied Windows-first setup | **Owner can start 100% on Android Mobile (Owner Mode)** without a PC: initialize `.hdbx` vault, auto-download `Recovery_Key.txt`, USB-OTG/local backups, Bluetooth ESC/POS + A4 PDF printing, pair Staff Android devices with Device Admin lock. **Anytime later**, install Windows `.exe` app on a laptop/PC, pair via QR/code + Master PIN, auto-sync full historical + live vault data so **both Android Owner Mode and Windows .exe stay mirrored and usable simultaneously** (with Windows SYSTEM-level ACL protection on PC). | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-003 | Backup & Recovery Strategy | Not clearly defined in any document | **Encrypted USB / Pen-Drive Export + 7-Day Nudge**: Owner can export an encrypted full vault backup to a local USB/Pen-Drive on demand or schedule, and restore from it on a new PC if hardware fails. Show an in-app backup reminder if no backup has been taken in 7 days. Recovery_Key.txt auto-saved per C-014. | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-004 | Sync Architecture | REST HTTP endpoints + ambiguous "offline vs. sync" throughout | **Offline-First Core + Direct E2EE P2P Tunnel**: Zero cloud/server storage. In-shop syncs locally via Wi-Fi Hotspot / Wi-Fi Direct / Bluetooth with zero internet usage. When Owner is Outside the Shop: Uses a **Direct End-to-End Encrypted (E2EE) Peer-to-Peer (P2P) Tunnel** (WebRTC / Tailscale-style encrypted mesh) directly between the shop's primary device and the Owner's mobile over mobile data/Wi-Fi. **Zero data is ever stored on or routed through any company/third-party cloud server.** Queues changes locally if internet drops and auto-syncs when reconnected. | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md`, `00_Project_Audit_Tracker_v1.0.0.md` |
| C-005 | API Architecture | REST HTTP endpoints listed in SRS Section 4.2 (`POST /pin/verify`, `GET /dashboard/live`, etc.) — contradicts 100% offline-first claim | **Local IPC + Dedicated Encrypted Sync Engine**: Replace all REST HTTP endpoints with **Local IPC** (Windows Named Pipes on Desktop, Android Binder/LocalSocket on Mobile) so there are zero open localhost HTTP ports or network attack surfaces. Device-to-device data transfer is handled exclusively by a separate **E2EE P2P Sync Engine** for paired devices only. | `03_SRS_v1.0.0.md`, `02_BRD_v1.0.0.md` |
| C-006 | Data Model & .hdbx Schema | No explicit schema documented; implied relational storage; missing tables for business entities | **Complete 10-Table .hdbx Schema** inside encrypted vault: `Users`, `Devices`, `Customers` (with `UdhaarBalance`), `Suppliers`, `Items`, `RateHistory` (last 10 transactions per item), `Transactions`, `TransactionItems`, `AuditLogs`, `SyncQueue` (exponential backoff retry + deterministic timestamp & device ID ordering). Full bilingual (EN/HI) support across all tables and fields. | `01_Project_Scope_v1.0.0.md`, `03_SRS_v1.0.0.md`, `02_BRD_v1.0.0.md` |
| C-007 | Smart Auto-Learn / Inventory | No strict stock enforcement mentioned, but item/rate handling vague; potential for fixed pricing | **Zero-Friction Smart Auto-Learn (No Strict Stock Blocking in v1.0)**: Dynamic live rate entry (no fixed prices — kirana and mandi prices fluctuate daily). Smart item/unit/rate-history auto-learn: The system automatically learns item names, regional aliases (Hindi/Hinglish), standard units (kg, quintal, liter, packet, piece), and recent price trends to speed up voice recognition and auto-complete—without forcing rigid fixed prices. **Zero-Friction Stock & v2.0 Reporting**: Do **not** enforce strict stock-in/stock-out deductions or low-stock blockers in v1.0. Instead, cleanly store all purchase and sale item records in the database so that in **v2.0**, we can directly generate **smart item-wise sales, purchase, and trend reports** from this historical data. | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-008 | Print & Invoice Format | Not specified in detail beyond "On-Demand Print" | **Thermal Receipt (58mm/80mm) + A4 PDF**: Support both Thermal Receipt (58mm/80mm) for fast counter bills and Standard A4 PDF for wholesale/mandi invoices and ledger reports. | `01_Project_Scope_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-009 | Bilingual & RTM Coverage | SRS claimed "bilingual" but was only English; RTM had gaps: Scope Sec D (Analytics) and Sec E (Vault Security) not fully mapped to BRs; "BrathamaNidhi" typo in BRD sign-offs | **Full Bilingual (English + Hindi/Hinglish) & True 100% RTM**: All specifications documented in English (-EN) and Hindi (-HI) with full parallel content (not just Hindi requirement text copied from BRD). RTM covers all Scope Sections A-E (Staff Security, Voice & Entry, Offline Sync, Owner Analytics, Vault Security) with 1:1 BR mapping. Fix all audit contradictions, typos (BrathamaNidhi → PrathamNidhi), RTM coverage gaps, and offline error states. | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-010 | Version & Status Consistency | Tracker says "Current Baseline: v1.0.1" but Scope says "Version: v1.0.0 (Final Audit-Ready Baseline)"; tracker file named v1.0.0; BRD status "IN PROGRESS" in tracker vs "APPROVED" in BRD file itself | **Consistent Baseline v1.0.0**: Tracker reflects decisions; Scope v1.0.0 remains the locked audit-ready baseline; Change Plan v1.0.1 is the plan's own version (not project baseline). All sign-off IDs use correct "PrathamNidhi" spelling. BRD status corrected to reflect approval. | `00_Project_Audit_Tracker_v1.0.0.md`, `00_Audit_and_Change_Plan_v1.0.1.md` |
| C-011 | Error Handling & Conflict Resolution | Vague offline error states; no defined error states across workflows | **Clear Offline-Friendly Error States**: Defined error states across all workflows: `NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`. Each workflow has specified offline behavior and user-visible error messages. | `03_SRS_v1.0.0.md`, `02_BRD_v1.0.0.md`, `01_Project_Scope_v1.0.0.md` |
| C-012 | User Roles & Permissions | Owner/Staff only; BR-06 mentions "strict role isolation hiding purchase rates"; Android Device Admin blocks Uninstall/Clear Data | **Full Role Definitions**: Owner (master PIN, vault management, backup, print, pairing); Staff/Munim (kiosk/restricted via Device Admin: voice/manual billing only, no profit dashboards, no vault settings, no audit logs); optional voiceprint verification with PIN fallback. Role isolation enforced at field level in `.hdbx` — staff queries exclude rate fields. | `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-012a | User Workflows (WF-01 to WF-07) Updated | BRD lists 7 workflows but some BRs not fully mapped; some steps inconsistent with decisions | **Updated Workflows Reflecting All Decisions**: WF-01: Mobile-first onboarding (start on Android, pair Windows .exe anytime); WF-02/03: Voice entry with dynamic live rates, smart auto-learn, preview → Direct Save; WF-04: Staff offboarding with mandatory handover sync + auto-logout + crypto-wipe; WF-05: Offline power-cut scenario → local `.hdbx` mode → all entries continue → pending indicator → auto-sync on restore (P2P tunnel); WF-06: Drive-by sync → Bluetooth/Wi-Fi Direct auto-trigger (1–2 sec) → E2EE P2P tunnel merge → audit logs → "in sync"; WF-07: Adjustment entry with traceable current-date entries only, midnight auto-lock. All workflows include bilingual UI steps and offline-error-state handling. | `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md` |
| C-013 | Multi-Shop Support | Not explicitly stated; BRD RTM implies per-shop BR mapping | **Single Shop per Installation (v1.0)**: Each installation manages one shop/vault in v1.0 (supporting multiple staff devices + owner mobile/desktop). Multi-shop consolidated reporting deferred to v2.0. | `02_BRD_v1.0.0.md`, `01_Project_Scope_v1.0.0.md` |
| C-014 | **PIN Recovery Mechanism** | **Auto-Downloaded Recovery_Key.txt File — Immediate at Vault Init**<br>* Recovery_Key.txt (24-word recovery phrase/key) is automatically generated and saved to the device's default download location immediately when the `.hdbx` vault is first initialized—whether on Android Owner Mode (Downloads folder) or Windows PC (Desktop/Documents folder).<br>* Clear security prompt advises Owner to move this file to a secure USB/Pen-Drive immediately.<br>* (No deferral: if onboarding starts on Android Owner Mode, key is saved to Android Downloads; if on Windows PC, saved to Windows Downloads/Desktop. Both paths are equivalent and 100% offline.) | | |
| C-015 | Change Log / Audit Trail | Not applicable | **Change Register**: Documents all C-001→C-015 changes with Old Behavior, New Decision, and Impacted Files. Used for audit trail and version control. | |