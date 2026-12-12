# 02_BRD_v1.0.0.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Document ID:** `PrathamNidhi-DOC-02-BRD`  
**Version:** `v1.0.0`  
**Effective Date:** 27-Nov-2026  
**Derived From:** `01_Project_Scope_v1.0.0.md` (Step 1 — APPROVED/LOCKED)  
**Language:** Bilingual (`-EN` + `-HI`)

---

## 1. Business Requirements (BR-01 to BR-35)

### BR-01 to BR-10: Onboarding & Staff Security
| BR ID | Requirement (EN) | आवश्यकता (HI) | Priority |
|-------|------------------|-------------------|----------|
| BR-01 | Owner Master PIN mandatory for all admin actions; role isolation applies to all admin actions | मालिक मास्टर PIN सभी प्रशासनिक क्रियाओं के लिए अनिवार्य, भूमिका अलगाव सभी प्रशासनिक क्रियाओं पर लागू होता है | High |
| BR-02 | Shop profile setup with locale selection (EN/HI) | दुकान प्रोफाइल सेटअप जिसमें locale चयन (EN/HI) शामिल है | High |
| BR-03 | Staff/Munim account creation with role isolation | स्टाफ/मुनीम अकाउंट बनाना जिसकी role-आधारित गोपनीयता है | High |
| BR-04 | Owner device-pairing approval for staff devices | मालिक डिवाइस-पेयरिंग अनुमोदन स्टाफ डिवाइस के लिए | Medium |
| BR-05 | Optional speaker voiceprint verification with PIN fallback | वैकल्पिक स्पीकर वॉइसप्रिंट सत्यापन PIN फॉलबैक के साथ | Medium |
| BR-06 | Strict role isolation hiding purchase rates from staff | सख्त रोल-आधारित गोपनीयता—स्टाफ को खरीद भाव नहीं दिखेंगे | High |
| BR-07 | Android Device Admin lock blocking app Uninstall (Staff kiosk mode only; Owner Mode has full access) | Android Device Admin लॉक से ऐप Uninstall ब्लॉक (स्टाफ कियोस्क मोड केवल; Owner Mode में पूर्ण पहुँच) | High |
| BR-08 | Android Device Admin lock blocking Clear Data (Staff kiosk mode only; Owner Mode has full access) | Android Device Admin लॉक से Clear Data ब्लॉक (स्टाफ कियोस्क मोड केवल; Owner Mode में पूर्ण पहुँच) | High |
| BR-09 | Staff deactivation enforces mandatory handover sync | स्टाफ हटाने पर अनिवार्य हैंडओवर सिंक enforce होगा | High |
| BR-10 | Staff deactivation enforces instant auto-logout + local cache crypto-wipe | स्टाफ हटाने पर तुरंत ऑटो-लॉगआउट व लोकल cache crypto-wipe enforce होगा | High |

### BR-11 to BR-20: Voice Engine & Smart Entry Workflows
| BR ID | Requirement (EN) | आवश्यकता (HI) | Priority |
|-------|------------------|-------------------|----------|
| BR-11 | Single-tap mic with offline near-field noise cancellation (VAD) | 1-टैप माइक, ऑफलाइन नियर-फील्ड नॉइज़ सप्रेशन (VAD) | High |
| BR-12 | Shop-specific custom vocabulary learning | दुकान-विशिष्ट कस्टम डिक्शनरी लर्निंग | High |
| BR-13 | 3-in-1 entry: Sale/Bikri, Purchase/Kharid, Expense/Kharcha with dynamic live rates (no fixed prices) | 3-in-1 एंट्री: बिक्री/Sale, खरीद/Purchase, खर्चा/Expense डायनामिक लाइव रेट (नहीं Fixed Price) | High |
| BR-14 | Purchase entry without forcing item-wise purchase rate; smart auto-learn of items/units/aliases | हर आइटम का अलग खरीद भाव डालना अनिवार्य नहीं; स्मार्ट ऑटो-लर्न of items/units/aliases | Medium |
| BR-15 | Galla Cash In/Out tracking without blocking customer credit limits | गल्ला Cash In/Out ट्रैकिंग (बिना क्रेडिट-लिमिट ब्लॉक के) | High |
| BR-16 | Auto-Midnight Day-Lock at 11:59 PM default | डिफ़ॉल्ट `11:59 PM` पर Auto-Midnight Day-Lock | High |
| BR-17 | Back-date prevention: only current date entries editable | बैक-डेट रोक: केवल चालू दिन की एंट्रियां संपादित योग्य | High |
| BR-18 | Traceable adjustments via current-date entries only | केवल आज की तारीख में एडजस्टमेंट एंट्रियां ट्रेसेबल | High |
| BR-19 | Soft-delete (IsActive = 0) preserved in audit logs | सॉफ्ट-डिलीट `IsActive = 0` ऑडिट लॉग में सुरक्षित | Medium |
| BR-20 | Past dates auto-lock at midnight even when Owner away | मालिक के बाहर रहने पर भी मध्यरात्रि को पिछला दिन लॉक | High |

### BR-21 to BR-35: Offline Resilience, Sync, Analytics, Languages, Accessibility & SuperAdmin Count
| BR ID | Requirement (EN) | आवश्यकता (HI) | Priority |
|-------|------------------|-------------------|----------|
| BR-21 | Uninterrupted local `.hdbx` recording during power cuts; in-shop: Wi-Fi Hotspot/Wi-Fi Direct/Bluetooth (zero internet), outside-shop: E2EE P2P Tunnel | बिजली कटने पर निर्बाध लोकल `.hdbx` रिकॉर्डिंग; अंदर-शॉप: Wi-Fi Hotspot/Wi-Fi Direct/Bluetooth (शून्य इंटरनेट), बहार-शॉप: E2EE P2P Tunnel | High |
| BR-22 | Offline sync time-lock on staff devices; sync queues locally if internet drops and auto-syncs when reconnected | स्टाफ ऑफलाइन सिंक टाइम-लॉक; अगर इंटरनेट गिर जाए तो स्थानीय रूप से बदलाव जमा करे और फिर से कनेक्ट होने पर ऑटो-सिंक | Medium |
| BR-23 | Un-synced time-gap indicator on Owner's dashboard; reflects P2P sync status | मालिक के डैशबोर्ड पर अनसिंक्ड टाइम-गैप इंडिकेटर; P2P सिंक स्टेटस दर्शाता है | Medium |
| BR-24 | Opportunistic drive-by Bluetooth/Wi-Fi Direct sync (1–2 sec); outside-shop: E2EE P2P Tunnel over mobile data/Wi-Fi | ड्राइव-बाय Bluetooth/Wi-Fi Direct सिंक (1–2 सेकंड); बहार-शॉप: मोबाइल डेटा/Wi-Fi पर E2EE P2P Tunnel | High |
| BR-25 | End-to-end encrypted peer transfer over mobile internet | मोबाइल इंटरनेट से एंड-टू-एंड एन्क्रिप्टेड पीयर ट्रांसफर | High |
| BR-26 | USB Admin Force-Pull without requiring staff PIN | USB `Admin Force-Pull` बिना स्टाफ PIN के | High |
| BR-27 | Date-wise incremental delta export/import (`Part 1, Part 2`) | डेट-वाइज़ इंक्रीमेंटल डेल्टा एक्सपोर्ट/इम्पोर्ट (`Part 1, Part 2`) | High |
| BR-28 | Import range audit logs with timestamps | इम्पोर्ट रेंज ऑडिट लॉग्स टाइमस्टैम्प के साथ | Medium |
| BR-29 | Live Galla (Cash-in-Hand), Net Profit, MoM/YoY comparison; print format thermal (58mm/80mm) + A4 PDF | लाइव गल्ला, नेट प्रॉफिट, MoM/YoY तुलना; प्रिंट फॉर्मेट थर्मल (58mm/80mm) + A4 PDF | High |
| BR-30 | Flexible accounting year (1 Apr–31 Mar default, 1 Jan–31 Dec, Custom/Diwali Muhurat option) | फ़्लेक्सिबल अकाउंटिंग वर्ष (डिफ़ॉल्ट 1 अप्रैल–31 मार्च, 1 जनवरी–31 दिसंबर, कस्टम/दीपावली मुहूर्त विकल्प) | High |
| BR-31 | Offline-Friendly Error States Across All Workflows: NO_CONNECTIVITY, SYNC_FAILED, CONFLICT_DETECTED, VAULT_LOCKED, PIN_FAILED, CLOCK_TAMPERING, BACKUP_PENDING | ऑफलाइन-फ्रेंडली एरर स्टेट्स: NO_CONNECTIVITY, SYNC_FAILED, CONFLICT_DETECTED, VAULT_LOCKED, PIN_FAILED, CLOCK_TAMPERING, BACKUP_PENDING | High |
| BR-32 | Bilingual Parity (English + Hindi) Across All UI and Technical Specifications | पूरे UI और तकनीकी विशिष्टताओं में बाइलिंगुअल समानता (English + Hindi) | High |
| BR-33 | 24-Language All-India UI (`en`, `hi`, `mwr`, `ur` RTL + 22 8th-Schedule languages) & Modular Offline Regional Voice Packs with TTS readout | 24-भाषा ऑल-इंडिया UI (`en`, `hi`, `mwr` मारवाड़ी, `ur` RTL + 22 8वीं अनुसूची की भाषाएँ) और ऑफलाइन क्षेत्रीय वॉइस पैक्स (TTS जवाब सहित) | High |
| BR-34 | GIGW 3.0 / WCAG 2.1 AA Accessibility: Full Screen Reader (TalkBack, Narrator, NVDA), High Contrast, Font Scaling (`A−/A/A+`), and Keyboard/Voice Navigation | GIGW 3.0 / WCAG 2.1 AA एक्सेसिबिलिटी: पूरा स्क्रीन रीडर (TalkBack, Narrator, NVDA), हाई कॉन्ट्रास्ट, बड़े अक्षर (`A−/A/A+`) और कीबोर्ड/वॉइस नेविगेशन | High |
| BR-35 | Anonymous Install/Online Count & Non-Intrusive SuperAdmin Notice/Ad Strip (0 KB business data leaves device; skips silently when offline) | अनाम इंस्टॉल/ऑनलाइन काउंट और बिना काम रोके SuperAdmin नोटिस/विज्ञापन पट्टी (0 KB व्यापार डेटा बाहर जाए; ऑफलाइन पर चुपचाप स्किप हो) | Medium |

---

## 2. User Workflows (WF-01 to WF-07)

### WF-01: New Shop Onboarding (Owner perspective)
1. Download/install `PrathamNidhi`
2. Set shop profile (name, locale EN/HI, accounting year)
3. Set Owner Master PIN + optional voiceprint
4. Pair staff devices (Android Device Admin auto-activates)
5. First entry: "Shop opens" — single-tap mic, auto-learn items
6. Save → live ledger updates, no auto-print
7. End-of-day: auto-lock at 11:59 PM

### WF-02: Daily Sale Entry (Shop floor, voice-first)
1. Single-tap mic → says "Sale ₹500, customer Rahul, chai"
2. AI parses Hinglish/Hindi → item, amount, customer
3. Preview on screen → 1-tap edit if needed
4. **Direct Save** → ledger updates instantly
5. Customer credit (udhaar) auto-increases if applicable
6. Galla cash-in reflected immediately

### WF-03: Daily Purchase Entry
1. Single-tap mic → says "Purchase ₹300, supplier Kumar, atta, 10kg"
2. AI parses → item, supplier, amount
3. No item-wise rate forced (rate stored in master)
4. Save → ledger updates, purchase rate hidden from staff per BR-06

### WF-04: Staff Offboarding
1. Owner deactivates staff account in dashboard
2. System enforces mandatory handover sync (all entries sync to Owner)
3. Instant auto-logout from staff device
4. Local cache crypto-wipe (historical data preserved on Owner system)
5. Android Device Admin locks Uninstall/Clear Data (if pending entries)

### WF-05: Offline Power-Cut Scenario
1. Power cuts → app switches to local `.hdbx` vault mode
2. All entries continue logging locally (no internet needed)
3. Pending indicator on Owner dashboard shows gap
4. When power/internet restores → automatic delta sync (BR-27)
5. No data loss; audit logs preserved

### WF-06: Drive-By Sync (Owner passes shop on bike)
1. Bluetooth/Wi-Fi Direct auto-triggers (1–2 sec burst)
2. End-to-end encrypted peer transfer (BR-25)
3. Delta files (`Part 1, Part 2`) merge into Owner vault
4. Import audit logs timestamped (BR-28)
5. Owner dashboard shows "in sync"

### WF-07: Adjustment Entry (Past-date correction)
1. Staff attempts edit on past-date entry
2. System blocks (BR-17/BR-18)
3. Only current-date adjustment entry allowed
4. Adjustment links to original bill reference
5. Soft-delete `IsActive = 0` in audit log
6. Midnight auto-lock freezes past dates

---

## 3. Initial Requirements Traceability Matrix (RTM)
**Scope ↔ BRD Mapping (Step 1 → Step 2)**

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
- **Total BRs:** 35 (BR-01 to BR-35)
- **Covered from Scope:** 100% (all Scope Sec A-E mapped)
- **Traceability:** Each BR references exact Scope section (e.g., BR-07 → Sec 3.A.7 Android Device Admin)
- **Out-of-Scope items** (Cloud, WhatsApp reminders, GST, UPI, credit blocks) explicitly not mapped

---
## 4. Acceptance Criteria (per BR)
- **AC-XX:** BR-XX implemented when (a) feature functional in EN, (b) Hindi translation verified, (c) audit sign-off obtained, (d) RTM entry updated.

## 5. Sign-Off Block (BRD)

| Role | Name / Title | Signature / Approval ID | Date |
| :--- | :--- | :--- | :--- |
| **Business Analyst** | BA Lead | `APPROVED-BA-PrathamNidhi-BRD-v1.0.0` | 27-Nov-2026 |
| **Technical Lead** | System Architect | `APPROVED-TL-PrathamNidhi-BRD-v1.0.0` | 27-Nov-2026 |
| **Product Owner** | Shop Sponsor | `APPROVED-PO-PrathamNidhi-BRD-v1.0.0` | 27-Nov-2026 |

---
## 6. Next Step: SRS creation (`03_SRS_v1.0.0.md`) from BRD, starting BR-01 to BR-10 technical specs.

**Derived from:** `01_Project_Scope_v1.0.0.md` (audit-approved v1.0.0 baseline)