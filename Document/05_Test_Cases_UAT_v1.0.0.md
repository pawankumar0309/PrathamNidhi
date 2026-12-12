# 05_Test_Cases_UAT_v1.0.0.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Tagline (EN):** *Smart & Fast Voice AI — 100% Offline, 100% Secure, Your Data Stays Only With You.*  
**Tagline (HI):** *स्मार्ट और तेज़ वॉइस AI — 100% ऑफलाइन, 100% सुरक्षित, आपका डेटा सिर्फ़ आपके पास।*  
**Document ID:** `PrathamNidhi-DOC-05-QA-UAT`  
**Version:** `v1.0.0`  
**Effective Date:** 12-Dec-2026  
**Derived From:** `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md`, `04_Architecture_DB_v1.0.0.md`  
**Language:** Bilingual (`-EN` + `-HI` — Simple, Example-Driven Test Guide)

---

## PART A: ENGLISH QA & UAT TEST SUITE (`PrathamNidhi-QA-EN-v1.0.0`)

### 1. Onboarding, Roles & Device Admin (`TC-01` to `TC-08` | `BR-01`–`BR-10`)

| Test ID | BR Ref | Test Case (Simple Steps) | Expected Result | Concrete Example |
| :--- | :--- | :--- | :--- | :--- |
| `TC-01` | `BR-01` | Fresh install on Android Owner Mode → set shop profile & 4–8 digit Master PIN. | `.hdbx` vault initializes, `Recovery_Key.txt` (24 words) saves to `Downloads`, PIN required for admin actions. | Owner sets PIN `4829`; wrong PIN entered 5 times triggers lockout (`PIN_FAILED`). |
| `TC-02` | `BR-02` | Select UI locale during setup (`en`, `hi`, `mwr`, `ur`, etc.). | All labels update immediately in chosen language; `ur` switches layout to RTL. | Selecting `hi` changes "Save" button to "सेव करें" with zero blank text. |
| `TC-03` | `BR-03`, `BR-04` | Create Staff account → pair Staff phone via QR/code → Owner approves. | Staff phone pairs in restricted Kiosk Mode; unpaired devices are rejected. | Staff "Raju" scans Owner QR; Owner taps "Approve" on main phone. |
| `TC-04` | `BR-05` | Enroll optional speaker voiceprint → test login with voice + PIN fallback. | Matching voice (>= 85%) unlocks; noisy/failed voice falls back cleanly to PIN. | Raju speaks his passphrase in quiet room → unlocks; in loud mandi → PIN box appears. |
| `TC-05` | `BR-06` | Open ledger & dashboard on Staff phone. | Purchase unit rates, Net Profit, and Audit Logs are completely hidden (`IsPurchaseRateHidden`). | Raju sees Sale ₹500, but cannot see that Owner bought the item for ₹380. |
| `TC-06` | `BR-07`, `BR-08` | With 1 unsynced sale in `SyncQueue`, try to Uninstall or Clear Data on Staff phone. | Android `DeviceAdminReceiver` blocks Uninstall and Clear Data until sync finishes. | Raju tries App Info → Uninstall while offline → OS blocks action with warning. |
| `TC-07` | `BR-09`, `BR-10` | Owner taps "Deactivate Staff" → observe handover & wipe. | Mandatory handover sync runs first, then Staff auto-logs out and local cache is AES-256 wiped; Owner keeps all history. | After Raju leaves, his phone is wiped, while Owner PC still has all his past bills. |
| `TC-08` | `C-002` | Later, install Windows `.NET 10` `.exe` → pair with Android Owner Mode via QR + PIN. | Full historical `.hdbx` data mirrors to PC; both Android Owner and Windows `.exe` stay usable. | 3 months of mobile bills appear on the new laptop in seconds. |

---

### 2. Voice AI & 3-in-1 Smart Entry (`TC-09` to `TC-16` | `BR-11`–`BR-20`)

| Test ID | BR Ref | Test Case (Simple Steps) | Expected Result | Concrete Example |
| :--- | :--- | :--- | :--- | :--- |
| `TC-09` | `BR-11`, `BR-12` | Turn off Wi-Fi/Mobile Data → tap Mic → speak in noisy shop with custom item name. | Silero VAD filters noise; offline ONNX ASR parses within `< 2 sec` and remembers custom aliases. | Spoken: *"Rahul ko 2 kilo sakkar udhaar 90 rupay"* → maps `sakkar` to `Sugar`. |
| `TC-10` | `BR-13` | Speak or type 3-in-1 entries: Sale, Purchase, Expense. | Correct `TxnType` saved; dynamic live rate accepted with zero fixed-price lock. | Sale ₹150, Purchase ₹1,200, Tea Expense ₹40 all save cleanly. |
| `TC-11` | `BR-14` | Save a Purchase entry with total ₹3,000 without entering per-item purchase rate. | Saves immediately without blocking; `ItemRateHistory` updates last 10 rates when provided. | Spoken: *"Kumar supplier se 10kg atta 300 rupay"* → saved with no rate error. |
| `TC-12` | `BR-15` | Record Udhaar Sale for a customer who already has ₹5,000 pending udhaar. | Sale is **not blocked** (no credit-limit block in v1.0); `UdhaarBalance` & `Galla` update accurately. | Rahul's udhaar updates from ₹5,000 to ₹5,500; cash drawer unchanged for udhaar. |
| `TC-13` | `C-008` | Save a bill → check if printer auto-prints → then tap **Print** / say *"Print karo"*. | **Save First, Print On-Demand:** Saving updates list without auto-printing; print runs only on command (58mm/80mm ESC/POS or A4 PDF). | Counter bill prints on 58mm thermal; wholesale invoice exports as A4 PDF. |
| `TC-14` | `BR-16`, `BR-20` | Advance test clock to `11:59 PM` (with Owner offline/away) → check past date entries. | Auto-Midnight Day-Lock sets `IsLocked = 1` automatically at `11:59 PM`. | At `12:00 AM`, yesterday's bills show a lock icon and cannot be edited. |
| `TC-15` | `BR-17` | Try to create or edit a bill for yesterday's date. | Back-date creation and editing are strictly blocked. | Staff tries changing date to `10-Dec` → blocked with Day-Lock message. |
| `TC-16` | `BR-18`, `BR-19` | Fix yesterday's wrong entry via current-date **Adjustment / Wapsi**; soft-delete a today's entry. | Adjustment creates a new current-date row linked via `RefBillId`; delete sets `IsActive = 0` and writes `ActivityLog`. | Today's `-₹450` adjustment links to Bill `#104`; deleted bill stays visible in Owner Activity Log. |

---

### 3. Offline Sync, `.hdbx` Vault & Anti-Ransomware (`TC-17` to `TC-24` | `BR-21`–`BR-30`)

| Test ID | BR Ref | Test Case (Simple Steps) | Expected Result | Concrete Example |
| :--- | :--- | :--- | :--- | :--- |
| `TC-17` | `BR-21`, `BR-22` | Cut power/internet completely → record 20 bills on Staff device. | All 20 bills save to local `.hdbx` and queue in `SyncQueue`; offline sync timer tracks gap. | Zero downtime during a 4-hour power cut. |
| `TC-18` | `BR-23`, `BR-24` | Owner walks/rides past shop with Bluetooth/Wi-Fi Direct ON. | Drive-By burst sync transfers pending delta in `1–2 sec`; Owner dashboard updates from "Out-of-Sync" to "In Sync". | 20 offline bills reach Owner phone in ~1.5 seconds without internet. |
| `TC-19` | `BR-25` | Owner is outside shop on mobile data → Staff syncs via E2EE P2P Tunnel. | X25519 + AES-256-GCM P2P tunnel syncs directly; zero packets touch any cloud database. | Packet capture shows only encrypted P2P frames, zero cloud server IPs. |
| `TC-20` | `BR-26`, `BR-27`, `BR-28` | Plug USB pen-drive → run `Admin Force-Pull` without Staff PIN; test `.deltapart1`/`.deltapart2` import. | Delta exports/imports cleanly without duplicates; `ActivityLog` records exact imported timestamp range. | Importing `Part 1` twice does not double-count ₹500 sale. |
| `TC-21` | `Sec 3.E` | Copy `.hdbx` file to another PC and try opening with a standard SQLite browser. | File cannot be opened or read without hardware key + PIN / `Recovery_Key.txt`. | SQLite viewer fails with "file is not a database / encrypted". |
| `TC-22` | `Sec 3.E` | Simulate external script trying to rename `.hdbx` to `.hdbx.locked` or delete it on Windows. | `SYSTEM` ACL + Guard Service blocks modification; if corrupted, shadow snapshot recovers in `< 1 sec`. | Ransomware simulator receives `Access Denied`. |
| `TC-23` | `BR-29` | Load 5–10 years of synthetic data (50,000+ txns) → open Live Galla, Net Profit, MoM/YoY, Udhaar Aging. | Reports render in `< 1 second` via Hot/Cold archiving and indexes. | 10-year MoM item comparison loads in ~350 ms. |
| `TC-24` | `BR-30` | Switch Accounting Year (`1 Apr–31 Mar`, `1 Jan–31 Dec`, `Custom/Diwali`) and run year-end close. | Closed year archives to Cold vault; customer `UdhaarBalance` carries forward accurately. | ₹1,200 pending udhaar on 31-Mar appears as opening balance on 01-Apr. |

---

### 4. 7 Offline Error States (`TC-25` to `TC-31` | `BR-31`)

| Test ID | Error Code | Trigger Condition | Expected Behaviour & Example |
| :--- | :--- | :--- | :--- |
| `TC-25` | `NO_CONNECTIVITY` | Sync tapped while offline. | Entry stays safe in `.hdbx` + `SyncQueue`; banner says *"Offline — saved safely, will auto-sync"*. |
| `TC-26` | `SYNC_FAILED` | P2P tunnel drops mid-transfer. | Retries with exponential backoff; partial packet discarded cleanly (no corrupt half-bill). |
| `TC-27` | `CONFLICT_DETECTED` | Two devices edit same active-day bill offline. | Deterministic order flags conflict; Owner chooses which version to keep. |
| `TC-28` | `VAULT_LOCKED` | Vault key missing / hardware changed. | Prompts for Master PIN or 24-word `Recovery_Key.txt` to unlock. |
| `TC-29` | `PIN_FAILED` | 5 consecutive wrong PIN attempts. | Temporary lockout + audit log entry; Owner can unlock via `Recovery_Key.txt`. |
| `TC-30` | `CLOCK_TAMPERING` | Device date manually rolled back (`12-Dec` → `10-Dec`). | Entry blocked immediately by comparing against `ActivityLog` timestamp. |
| `TC-31` | `BACKUP_PENDING` | 7 days elapsed since last USB backup. | Non-blocking friendly nudge banner on Owner dashboard: *"7 days since last USB backup"*. |

---

### 5. 24-Language UI, Offline Voice Packs & GIGW 3.0 Accessibility (`TC-32` to `TC-36` | `BR-32`–`BR-34`)

| Test ID | BR Ref | Test Case (Simple Steps) | Expected Result & Example |
| :--- | :--- | :--- | :--- |
| `TC-32` | `BR-32`, `BR-33` | Switch UI across all 24 languages (`en`, `hi`, `mwr`, `ur`, + 20 others). | Zero missing keys (`mergeLocale` fallback works); `ur` flips layout cleanly to RTL. |
| `TC-33` | `BR-33` | Load an offline regional voice pack (e.g., `mwr` or `ta`) → turn off internet → speak entry. | Offline voice recognition + optional TTS confirmation work with 0 KB internet usage. |
| `TC-34` | `BR-34` | Enable **TalkBack (Android)** and **Narrator / NVDA (Windows `.NET 10`)** → complete a full Sale flow. | Every button, input, preview, and saved Galla total is read aloud accurately; keyboard-only (`Tab`/`Enter`/`F2`) works on PC. |
| `TC-35` | `BR-34` | Open **Accessibility Drawer** → toggle High Contrast, Invert Colors, `A+` font size, Large Cursor, Reduce Motion. | UI stays readable with zero clipped text or overlapping buttons (`WCAG 2.1 AA` contrast >= 4.5:1). |
| `TC-36` | `Sec 3.E` | Monitor network traffic (Wireshark / Android Profiler) for 24 hours across all features. | **Zero external telemetry, zero analytics calls, zero cloud endpoints** contacted. |

---

### 6. End-to-End UAT Scenarios (`UAT-01` to `UAT-07` | `WF-01`–`WF-07`)

* **`UAT-01` (New Shop Onboarding):** Shop owner downloads Android app → sets PIN → saves `Recovery_Key.txt` → pairs 1 staff phone → records first voice sale → waits for `11:59 PM` auto-lock.
* **`UAT-02` (Rush-Hour Voice Sale):** Busy kirana counter → 1-tap mic → *"Rahul 500 chai udhaar"* → 1-tap Save → Galla & Rahul's Udhaar update instantly → tap Print for 58mm receipt.
* **`UAT-03` (Mandi Purchase Entry):** *"Kumar se 5000 ka gehu kharida"* → saves without forcing per-kg rate → Staff cannot see purchase cost on their screen.
* **`UAT-04` (Staff Leaving Job):** Owner deactivates staff → pending ₹1,800 sales sync first → staff phone auto-logs out and crypto-wipes → Owner keeps 100% history.
* **`UAT-05` (Power & Net Outage):** 6-hour outage → 35 bills entered offline → power returns → P2P tunnel syncs all 35 bills automatically.
* **`UAT-06` (Drive-By Bike Sync):** Owner rides past shop → Bluetooth/Wi-Fi Direct transfers day's delta in 1.5 seconds → dashboard turns green ("In Sync").
* **`UAT-07` (Past-Date Mistake):** Yesterday's ₹500 bill needed to be ₹450 → Staff blocked from editing yesterday → creates today's `-₹50` Adjustment linked to original bill → Audit Log records full trail.

---
---

## PART B: हिंदी QA और UAT टेस्ट गाइड (`PrathamNidhi-QA-HI-v1.0.0`)

### 1. मुख्य टेस्ट केसेज़ (सरल भाषा और उदाहरणों सहित)

* **ऑनबोर्डिंग, रोल और स्टाफ सुरक्षा (`TC-01` – `TC-08`):**
  * **टेस्ट:** मालिक Android पर पिन सेट करता है → `Recovery_Key.txt` अपने आप `Downloads` में सेव होती है। स्टाफ फ़ोन पर खरीद भाव व मुनाफा नहीं दिखता, और पेंडिंग डेटा रहने तक स्टाफ ऐप **Uninstall / Clear Data** नहीं कर सकता।
  * **उदाहरण:** स्टाफ "राजू" को हटाने पर पहले उसकी सारी पेंडिंग एंट्री मालिक के पास सिंक होंगी, फिर उसका फ़ोन तुरंत लॉगआउट व क्रिप्टो-वाइप हो जाएगा।
* **वॉइस AI और 3-in-1 एंट्री (`TC-09` – `TC-16`):**
  * **टेस्ट:** बिना इंटरनेट माइक दबाकर बोलने पर `< 2 सेकंड` में Sale, Purchase, Expense व Galla एंट्री प्रीव्यू में आए; **Save** करने पर ऑटो-प्रिंट न हो (प्रिंट केवल *"Print karo"* या बटन दबाने पर निकले); और रात `11:59 PM` के बाद पिछला दिन लॉक हो जाए।
  * **उदाहरण:** *"राहुल को 2 किलो शक्कर उधार 90 रुपये"* बोलने पर तुरंत उधार जुड़ेगा, और कल के बिल की गलती केवल आज **Adjustment** एंट्री से सुधरेगी।
* **ऑफलाइन सिंक, `.hdbx` तिजोरी और एंटी-रैनसमवेयर (`TC-17` – `TC-24`):**
  * **टेस्ट:** बिजली/नेट कटने पर भी एंट्री जारी रहे; मालिक के दुकान के बाहर से गुजरते ही **1–2 सेकंड** में Drive-By सिंक हो; Windows `.exe` पर कोई वायरस `.hdbx` का नाम न बदल पाए; और 10 साल के डेटा पर भी रिपोर्ट `< 1 सेकंड` में खुले।
* **7 ऑफलाइन एरर स्टेट्स (`TC-25` – `TC-31`):**
  * **टेस्ट:** `NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING` (अगर कोई फ़ोन की तारीख पीछे करे तो एंट्री ब्लॉक हो), और `BACKUP_PENDING` (7 दिन में USB बैकअप रिमाइंडर)।
* **24 भाषाएँ और GIGW 3.0 स्क्रीन रीडर (`TC-32` – `TC-36`):**
  * **टेस्ट:** सभी **24 भाषाएँ** (`ur` दाएँ-से-बाएँ `RTL` और `mwr` मारवाड़ी सहित) बिना किसी खाली टेक्स्ट के चलें; ऑफलाइन रीजनल वॉइस पैक + बोलकर पुष्टि (TTS) काम करे; और **TalkBack (Android)** व **Narrator/NVDA (Windows `.NET 10`)** से एक दृष्टिबाधित यूज़र पूरा बिल बना व सेव कर सके।

### 2. असल दुकान के 7 UAT दृश्य (`UAT-01` – `UAT-07`)
1. **नया सेटअप:** मोबाइल से शुरुआत + `Recovery_Key.txt` + स्टाफ पेयरिंग।
2. **भीड़ में वॉइस बिल:** 1-टैप माइक → सेव → ज़रूरत पर 58mm प्रिंट।
3. **मंडी खरीद:** बिना हर आइटम का भाव डाले कुल खरीद सेव (स्टाफ से छुपा हुआ)।
4. **स्टाफ छुट्टी/बदलाव:** अनिवार्य सिंक + क्रिप्टो-वाइप।
5. **लाइट/नेट बंद:** 6 घंटे ऑफलाइन काम + नेट आने पर ऑटो P2P सिंक।
6. **बाइक से Drive-By सिंक:** दुकान के पास से गुजरते ही 1.5 सेकंड में डेटा मालिक के पास।
7. **पुरानी गलती का सुधार:** बैक-डेट ब्लॉक + आज की तारीख में `Adjustment` एंट्री।

---

## 3. Traceability Matrix & Sign-Off (`PrathamNidhi-QA-SIGN-v1.0.0`)
* **100% Coverage:** `TC-01`–`TC-36` and `UAT-01`–`UAT-07` cover all **34 Business Requirements (`BR-01` → `BR-34`)** and **7 Workflows (`WF-01` → `WF-07`)**.

| Role | Name / Title | Approval ID | Date |
| :--- | :--- | :--- | :--- |
| **QA & Security Lead** | Quality Assurance Lead | `APPROVED-QA-PrathamNidhi-UAT-v1.0.0` | 12-Dec-2026 |
| **Technical Lead** | System Architect | `APPROVED-TL-PrathamNidhi-UAT-v1.0.0` | 12-Dec-2026 |
| **Product Owner** | Shop Sponsor | `PENDING-PO-REVIEW` | 12-Dec-2026 |
