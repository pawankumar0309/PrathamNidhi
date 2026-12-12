# 04_Architecture_DB_v1.0.0.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Tagline (EN):** *Smart & Fast Voice AI — 100% Offline, 100% Secure, Your Data Stays Only With You.*  
**Tagline (HI):** *स्मार्ट और तेज़ वॉइस AI — 100% ऑफलाइन, 100% सुरक्षित, आपका डेटा सिर्फ़ आपके पास।*  
**Document ID:** `PrathamNidhi-DOC-04-ARCH-DB`  
**Version:** `v1.0.0`  
**Effective Date:** 12-Dec-2026  
**Derived From:** `01_Project_Scope_v1.0.0.md`, `02_BRD_v1.0.0.md`, `03_SRS_v1.0.0.md`  
**Language:** Bilingual (`-EN` + `-HI` — Simple, Example-Driven Guide)

---

## PART A: ENGLISH ARCHITECTURE & DATABASE SPECIFICATION (`PrathamNidhi-ARCH-EN-v1.0.0`)

### 1. System Architecture & How Devices Work Together (Simple Overview)
`PrathamNidhi` works on a **Hybrid Multi-Device, Offline-First** design. There is **no cloud server**—your shop's data lives inside an encrypted `.hdbx` vault on your own phone or PC.

* **Mobile-First Start:** A shop owner can start 100% on an **Android phone (Owner Mode)** without buying a PC.
* **Add Windows PC Anytime:** Later, the owner can install the **Windows `.exe` (.NET 10)** app, scan a QR code + enter Master PIN, and both Android Owner Mode and Windows `.exe` stay mirrored.
* **Staff Kiosk Mode:** Staff use an Android phone in **Staff Mode** (locked with Android Device Admin). They can only enter daily sales/purchases/expenses—they cannot see purchase rates, profit, or uninstall the app while entries are pending.

> **Simple Example:**  
> Ramesh runs a kirana shop. He starts `PrathamNidhi` on his Android phone today. Three months later, he buys a laptop and installs `PrathamNidhi.exe`. He pairs it with his phone via QR code—now all 3 months of his hisab-kitab appear on the laptop automatically, without internet or any cloud server.

#### Clean Architecture Layers (Used on Both Android & Windows)
Every feature is split into 4 simple, strict layers so code stays clean and easy to test:
1. **`domain/`**: Pure business rules (e.g., "cannot edit yesterday's bill", "cash drawer = opening + sales - expenses"). Zero UI or database code.
2. **`application/`**: Step-by-step actions / Use Cases (e.g., `SaveTransactionUseCase`, `AutoDayLockUseCase`, `SyncDeltaUseCase`).
3. **`infrastructure/`**: Real hardware & storage drivers (`.hdbx` SQLCipher database, Bluetooth/Wi-Fi Direct, E2EE P2P tunnel, Offline Voice AI, ESC/POS printer, 24-language JSON files).
4. **`presentation/`**: Screens, buttons, Voice Mic UI, Accessibility Drawer, and ViewModels/Hooks.

---

### 2. Tech Stack & Black-Box Packaging

| Layer / Component | Chosen Technology | Why It Was Chosen (Simple Reason) |
| :--- | :--- | :--- |
| **Windows Desktop App** | **.NET 10 (LTS) — WPF / WinUI 3 (Native AOT Single-File `.exe`)** | Latest LTS, super-fast startup, single obfuscated `.exe` (no loose `.dll`/`.sql` files), built-in UI Automation for screen readers. |
| **Android Mobile App** | **Kotlin + Jetpack Compose** | Official native Android stack, clean `DeviceAdminReceiver` kiosk lock, smooth TalkBack screen-reader support, direct Bluetooth/USB-OTG access. |
| **`.hdbx` Encrypted Vault** | **SQLCipher (AES-256-CBC + HMAC-SHA512 TDE)** | Industry-standard encrypted SQLite engine. File extension is `.hdbx` and key is bound to device hardware (`DPAPI/TPM` on Windows, `Keystore` on Android). |
| **Offline Voice AI** | **Silero VAD + Sherpa-ONNX / Quantized Whisper + Custom Fuzzy Matcher** | Runs 100% on-device (< 2 sec), filters shop background noise, and learns local item/customer names offline. |
| **Offline TTS Feedback** | **Android Native Offline TTS / Windows SAPI5 Offline Voices** | Reads saved bill confirmation aloud (*"₹500 Rahul ke khate mein save hua"*) for visually impaired or busy users. |
| **E2EE P2P Sync** | **X25519 Key Exchange + AES-256-GCM** | Zero-Knowledge encrypted transfer over Bluetooth, Wi-Fi Direct, or direct WebRTC/P2P tunnel—zero cloud storage. |
| **Printing** | **Native ESC/POS (58mm/80mm) + Native A4 PDF** | Zero third-party paid SDKs; works over Bluetooth or USB. |

> **Simple Example (Black-Box Packaging):**  
> If someone opens `C:\Program Files\PrathamNidhi\`, they only see a single `PrathamNidhi.exe`—no `.db`, `.mdf`, `.sql`, or plain config files are exposed to copy or tamper with.

---

### 3. All-India 24 Languages, Offline Voice Packs & GIGW 3.0 Accessibility

#### A. 24-Language UI (`en`, `hi`, `mwr`, `ur` RTL + 22 8th-Schedule Languages)
* **Supported Languages:** English (`en`), Hindi (`hi`), Marwari (`mwr`), Urdu (`ur` with automatic Right-to-Left `RTL` layout), plus all remaining 22 8th-Schedule Indian languages (`as`, `bn`, `brx`, `doi`, `gu`, `kn`, `kok`, `ks`, `mai`, `ml`, `mni`, `mr`, `ne`, `or`, `pa`, `sa`, `sat`, `sd`, `ta`, `te`).
* **How It Works:** Every button, label, and error message comes from external JSON files (`en.json` base + `mergeLocale` fallback so missing keys never show blank text).
* **Modular Offline Voice Packs:** The base app ships with **Hindi + Hinglish + English** offline voice models. Shopkeepers in other states can download/side-load their regional voice pack (e.g., Gujarati, Marathi, Tamil, Telugu, Bengali, Marwari, MP, Chhattisgarhi) once—after that it works **100% offline**.

> **Simple Example:**  
> A shopkeeper in Bikaner selects **Marwari (`mwr`)** for the screen and speaks *"Rahul ne 500 ri chai udhaar likh de"*. The offline voice engine parses Customer = `Rahul`, Item = `Chai`, Amount = `₹500`, Type = `Udhaar Sale`, and speaks back confirmation if Voice Feedback is ON.

#### B. GIGW 3.0 / WCAG 2.1 AA Accessibility (For Visually Impaired & All Users)
* **Full Screen Reader Support:**
  * **Android:** 100% **TalkBack** labels (`contentDescription`, `LiveRegion` announcements when a bill saves or an error occurs).
  * **Windows (`.NET 10`):** 100% **Windows Narrator & NVDA** support (`AutomationProperties.Name`, full keyboard shortcuts `Tab`, `Enter`, `Esc`, `F2` Mic).
* **Accessibility Drawer:** One-tap drawer with **High Contrast / Dark Contrast**, **Invert Colors**, **Font Size (`A−` / `A` / `A+`)**, **Large Touch Targets / Cursor**, **Reduce Motion**, and **Voice-Guided Mode (Auto-TTS Readout)**.

> **Simple Example:**  
> A visually impaired shopkeeper turns ON **Voice-Guided Mode + TalkBack**. When they tap the big Mic button and say *"Cash sale 200 rupees sugar"*, the screen reader announces *"Preview: Cash Sale, Sugar, 200 rupees. Double tap to Save"*, and upon saving announces *"Saved. Today's Galla cash is 4,200 rupees."*

---

### 4. Vault Security, Anti-Ransomware & Staff Controls

1. **Hardware-Bound `.hdbx` Vault & `Recovery_Key.txt`:**
   * When the vault is created (on Android or Windows), the app immediately generates a **24-word `Recovery_Key.txt`** in the default Downloads/Documents folder and prompts the owner to move it to a safe USB pen-drive.
   * Without the hardware key OR the 24-word recovery key, copying the `.hdbx` file to another computer shows only unreadable encrypted bytes.
2. **Windows `SYSTEM`-Level ACL & 1-Second Shadow Recovery:**
   * A protected Windows guard service locks the `.hdbx` folder with `SYSTEM`-only permissions so ransomware or external apps cannot rename (`.locked`), encrypt, or delete it.
   * Append-only read-only shadow snapshots allow **1-second auto-recovery** if a power cut or corruption occurs.
3. **Android Device Admin Kiosk & Crypto-Wipe:**
   * In Staff Mode, if `SyncQueue` has pending unsynced records, `DeviceAdminReceiver` blocks **Uninstall** and **Clear Data**.
   * When the owner deactivates a staff member, the app forces a final handover sync, logs the staff out immediately, and runs an **AES-256 crypto-wipe** of local staff cache (while keeping all history safe on the Owner's vault).
4. **Auto-Midnight Day-Lock (`11:59 PM`) & Soft-Delete:**
   * At `11:59 PM` daily, all entries for that date lock (`IsLocked = 1`). Back-date edits are blocked even if the owner is away. Past mistakes can only be fixed via a new **current-date `Adjustment / Wapsi`** entry linked to the original bill.

> **Simple Example:**  
> On 10-Dec, staff entered ₹500 instead of ₹50. On 11-Dec morning, they try to edit 10-Dec's bill—the system blocks it (`Day Locked`). Instead, they create a current-date (11-Dec) **Adjustment** entry of `-₹450` linked to Bill `#104`. Both entries stay visible in the owner's audit log.

---

### 5. Complete 10-Table `.hdbx` Database Schema (No `Stock` Table in v1.0)

*Note: Per design, v1.0 has **no strict stock-blocking table**; `Transactions` and `TransactionItems` store clean item history so v2.0 can build trend reports automatically.*

```sql
-- 1. AppUser (Owner & Staff with Role Isolation)
CREATE TABLE AppUser (
    UserId          TEXT PRIMARY KEY,
    FullName        TEXT NOT NULL,
    Role            TEXT NOT NULL CHECK (Role IN ('OWNER', 'STAFF')),
    PinHash         TEXT NOT NULL,          -- Argon2id / PBKDF2-SHA256
    VoiceprintBlob  BLOB,                   -- Optional speaker verification
    PreferredLocale TEXT NOT NULL DEFAULT 'en',
    IsActive        INTEGER NOT NULL DEFAULT 1,
    CreatedAtUtc    TEXT NOT NULL
);

-- 2. UserDevice (Paired Owner & Staff Devices)
CREATE TABLE UserDevice (
    DeviceId        TEXT PRIMARY KEY,
    UserId          TEXT NOT NULL REFERENCES AppUser(UserId),
    DeviceName      TEXT NOT NULL,
    Platform        TEXT NOT NULL CHECK (Platform IN ('ANDROID', 'WINDOWS')),
    PublicKeyX25519 TEXT NOT NULL,          -- For E2EE P2P Sync
    IsApproved      INTEGER NOT NULL DEFAULT 0,
    LastSyncUtc     TEXT,
    DeviceAdminOn   INTEGER NOT NULL DEFAULT 0
);

-- 3. Customer (With Live Udhaar Balance)
CREATE TABLE Customer (
    CustomerId      TEXT PRIMARY KEY,
    Name            TEXT NOT NULL,
    Phone           TEXT,
    UdhaarBalance   REAL NOT NULL DEFAULT 0.0,
    IsActive        INTEGER NOT NULL DEFAULT 1,
    UpdatedAtUtc    TEXT NOT NULL
);

-- 4. Supplier (Hidden purchase details protected by role)
CREATE TABLE Supplier (
    SupplierId      TEXT PRIMARY KEY,
    Name            TEXT NOT NULL,
    Phone           TEXT,
    PayableBalance  REAL NOT NULL DEFAULT 0.0,
    IsActive        INTEGER NOT NULL DEFAULT 1,
    UpdatedAtUtc    TEXT NOT NULL
);

-- 5. Item (Smart Auto-Learn Master — No Fixed Price Lock)
CREATE TABLE Item (
    ItemId          TEXT PRIMARY KEY,
    CanonicalName   TEXT NOT NULL,
    AliasesJson     TEXT NOT NULL DEFAULT '[]', -- e.g. ["chini","sugar","shakkar"]
    DefaultUnit     TEXT NOT NULL DEFAULT 'pcs',
    LastSaleRate    REAL,
    IsActive        INTEGER NOT NULL DEFAULT 1
);

-- 6. ItemRateHistory (Last 10 Dynamic Rates per Item)
CREATE TABLE ItemRateHistory (
    RateId          TEXT PRIMARY KEY,
    ItemId          TEXT NOT NULL REFERENCES Item(ItemId),
    BillType        TEXT NOT NULL CHECK (BillType IN ('SALE', 'PURCHASE')),
    Rate            REAL NOT NULL,
    RecordedAtUtc   TEXT NOT NULL
);

-- 7. Bill (3-in-1: SALE, PURCHASE, EXPENSE, GALLA_IN, GALLA_OUT, ADJUSTMENT)
CREATE TABLE Bill (
    BillId          TEXT PRIMARY KEY,
    BillNumber      TEXT NOT NULL,
    BillType        TEXT NOT NULL CHECK (BillType IN ('SALE','PURCHASE','EXPENSE','GALLA_IN','GALLA_OUT','ADJUSTMENT')),
    PaymentMode     TEXT NOT NULL CHECK (PaymentMode IN ('CASH','UDHAAR','MIXED')),
    PartyId         TEXT,                   -- CustomerId or SupplierId
    TotalAmount     REAL NOT NULL,
    CashAmount      REAL NOT NULL DEFAULT 0.0,
    UdhaarAmount    REAL NOT NULL DEFAULT 0.0,
    RefBillId       TEXT,                   -- Links ADJUSTMENT to original bill
    BillDateLocal   TEXT NOT NULL,          -- YYYY-MM-DD (Current date enforced)
    IsLocked        INTEGER NOT NULL DEFAULT 0, -- 1 after 11:59 PM Auto-Lock
    IsActive        INTEGER NOT NULL DEFAULT 1, -- 0 = Soft-Deleted
    CreatedByUserId TEXT NOT NULL REFERENCES AppUser(UserId),
    OriginDeviceId  TEXT NOT NULL,
    CreatedAtUtc    TEXT NOT NULL
);

-- 8. BillItem (Line items; PurchaseRate hidden from Staff queries)
CREATE TABLE BillItem (
    LineId          TEXT PRIMARY KEY,
    BillId          TEXT NOT NULL REFERENCES Bill(BillId),
    ItemId          TEXT REFERENCES Item(ItemId),
    ItemNameSpoken  TEXT NOT NULL,
    Quantity        REAL NOT NULL DEFAULT 1.0,
    Unit            TEXT NOT NULL DEFAULT 'pcs',
    UnitRate        REAL,                   -- Nullable for Purchase (not forced)
    LineTotal       REAL NOT NULL
);

-- 9. ActivityLog (Append-Only Immutable History)
CREATE TABLE ActivityLog (
    ActivityId      TEXT PRIMARY KEY,
    EventType       TEXT NOT NULL,          -- CREATE, SOFT_DELETE, ADJUST, DAY_LOCK, USB_IMPORT, ROLE_BLOCK
    EntityTable     TEXT NOT NULL,
    EntityId        TEXT NOT NULL,
    DetailsJson     TEXT NOT NULL,
    ActorUserId     TEXT NOT NULL,
    DeviceId        TEXT NOT NULL,
    EventAtUtc      TEXT NOT NULL
);

-- 10. SyncQueue (Offline Queue with Deterministic Ordering)
CREATE TABLE SyncQueue (
    QueueId         TEXT PRIMARY KEY,
    PayloadCipher   BLOB NOT NULL,          -- AES-256-GCM encrypted delta
    LogicalClock    INTEGER NOT NULL,       -- Monotonic counter + Timestamp
    OriginDeviceId  TEXT NOT NULL,
    RetryCount      INTEGER NOT NULL DEFAULT 0,
    Status          TEXT NOT NULL CHECK (Status IN ('PENDING','SENT','ACKED','CONFLICT')),
    CreatedAtUtc    TEXT NOT NULL
);

-- Sub-Second Reporting Indexes (5-10 Years Data + Hot/Cold Archiving)
CREATE INDEX idx_bill_date_active ON Bill(BillDateLocal, IsActive, BillType);
CREATE INDEX idx_bill_party ON Bill(PartyId, BillDateLocal);
CREATE INDEX idx_sync_pending ON SyncQueue(Status, LogicalClock, OriginDeviceId);
```

* **Hot / Cold Vault Archiving (5–10 Years):** Closed accounting years (`1 Apr–31 Mar`, `1 Jan–31 Dec`, or `Diwali Muhurat`) auto-archive into read-only Cold `.hdbx` partitions while carrying forward `UdhaarBalance` to the new active Hot `.hdbx` vault—keeping daily queries under **1 second** even after 10 years.

> **Simple Example (Role Isolation in DB):**  
> When Staff opens the list, the app runs a query that excludes `PURCHASE` unit rates and `Net Profit` totals. Only `OWNER` PIN unlocks purchase rates and profit sheets.

---

### 6. Local IPC, E2EE P2P Sync & 7 Offline Error States

1. **Zero Open HTTP Ports (Local IPC Only):**
   * **Windows:** Named Pipes (`\\.\pipe\PrathamNidhi_IPC_<Hash>`).
   * **Android:** `LocalSocket` / `Binder`.
   * Zero `localhost` HTTP ports—external apps or malware on the PC/phone cannot probe an API port.
2. **Dual-Path Sync (Zero Cloud):**
   * **In-Shop:** Bluetooth / Wi-Fi Direct / Local Hotspot (`1–2 sec` Drive-By sync when staff passes by).
   * **Outside-Shop:** Direct **E2EE P2P Tunnel** (X25519 + AES-256-GCM) between paired devices over mobile data/Wi-Fi.
   * **USB `Admin Force-Pull` & Delta Files:** Exports date-wise encrypted `.deltapart1` / `.deltapart2` files without needing the staff PIN, and logs the exact imported timestamp range in `AuditLogs`.
3. **Conflict Resolution:** Ordered deterministically by `(LogicalClock, CreatedAtUtc, OriginDeviceId)`. If two devices edit the same active-day record offline, `CONFLICT_DETECTED` is raised and the Owner picks the winner.
4. **7 Offline-Friendly Error States (Unified Across WF-01 to WF-07):**
   * `NO_CONNECTIVITY` (saves locally to `.hdbx`, queues in `SyncQueue`)
   * `SYNC_FAILED` (exponential backoff retry, shows unsynced gap)
   * `CONFLICT_DETECTED` (owner manual pick prompt)
   * `VAULT_LOCKED` (requires Owner PIN or `Recovery_Key.txt`)
   * `PIN_FAILED` (lockout after 5 wrong tries)
   * `CLOCK_TAMPERING` (blocks entry if device clock was rolled back to cheat Day-Lock)
   * `BACKUP_PENDING` (7-day USB backup reminder nudge)

> **Simple Example (Clock Tampering Check):**  
> If a staff member changes their phone's date from `12-Dec` back to `10-Dec` to edit an old bill, the app compares the system clock with the last recorded `CreatedAtUtc` in `AuditLogs`, detects the rollback, raises `CLOCK_TAMPERING`, and blocks the entry.

---

### 7. Traceability Matrix (SRS ↔ Architecture)

| SRS / BR Group | Architecture Section Covered | Verification Target |
| :--- | :--- | :--- |
| `BR-01` to `BR-10` (Onboarding, Roles, Device Admin) | Sec 1, Sec 4, Sec 5 (`Users`, `Devices`) | Unit + Android Kiosk Test |
| `BR-11` to `BR-20` (Voice AI, 3-in-1, Day-Lock, Soft-Delete) | Sec 2, Sec 4, Sec 5 (`Transactions`, `RateHistory`) | Voice Latency (< 2s) + Midnight Lock Test |
| `BR-21` to `BR-32` (Offline Vault, E2EE P2P, USB, Print, Error States) | Sec 2, Sec 4, Sec 5, Sec 6 (`SyncQueue`, `AuditLogs`) | Drive-By Sync + Ransomware ACL Test |
| `BR-33` (24 Languages + Offline Voice Packs + TTS) | Sec 3.A | All 24 JSON Locales + RTL (`ur`) + TTS Test |
| `BR-34` (GIGW 3.0 / WCAG 2.1 AA Screen Reader & Drawer) | Sec 3.B | TalkBack + Windows Narrator/NVDA Audit |

---
---

## PART B: हिंदी आर्किटेक्चर और डेटाबेस विनिर्देश (`PrathamNidhi-ARCH-HI-v1.0.0`)

### 1. सिस्टम आर्किटेक्चर (सरल भाषा में — डिवाइस आपस में कैसे काम करते हैं)
`PrathamNidhi` पूरी तरह **हाइब्रिड मल्टी-डिवाइस, ऑफलाइन-फर्स्ट** सिस्टम है। इसमें **कोई क्लाउड सर्वर नहीं है**—आपकी दुकान का सारा डेटा आपके अपने फ़ोन या कंप्यूटर की एन्क्रिप्टेड `.hdbx` तिजोरी में रहता है।

* **मोबाइल से शुरुआत:** मालिक बिना कंप्यूटर खरीदे सीधे **Android फ़ोन (Owner Mode)** से 100% काम शुरू कर सकता है।
* **कभी भी Windows PC जोड़ें:** बाद में जब चाहें लैपटॉप/PC पर **Windows `.exe` (.NET 10)** डालकर QR कोड + मास्टर PIN से पेयर करें—दोनों पर एक जैसा लाइव डेटा चलेगा।
* **स्टाफ कियोस्क मोड:** स्टाफ के फ़ोन पर **Staff Mode** (Android Device Admin लॉक) चलेगा। स्टाफ सिर्फ़ रोज़ की बिक्री/खरीद/खर्चा डाल सकेगा—उसे खरीद भाव, मुनाफा या बिना सिंक किए ऐप अनइंस्टॉल करने की अनुमति नहीं होगी।

> **आसान उदाहरण:**  
> रमेश जी अपनी किराना दुकान पर आज सिर्फ़ Android फ़ोन में `PrathamNidhi` शुरू करते हैं। 3 महीने बाद वे लैपटॉप लेते हैं और `PrathamNidhi.exe` इंस्टॉल करके QR कोड से जोड़ते हैं—बिना इंटरनेट या क्लाउड के उनका 3 महीने का पूरा हिसाब लैपटॉप पर भी आ जाता है।

#### Clean Architecture की 4 साफ़ परतें (Android और Windows दोनों में)
1. **`domain/`**: शुद्ध बिज़नेस नियम (जैसे "कल का बिल एडिट नहीं हो सकता") — यहाँ UI या डेटाबेस का कोई कोड नहीं होगा।
2. **`application/`**: काम करने के स्टेप्स / Use Cases (जैसे `SaveTransactionUseCase`, `AutoDayLockUseCase`)।
3. **`infrastructure/`**: असली हार्डवेयर व स्टोरेज (`.hdbx` डेटाबेस, Bluetooth/Wi-Fi Direct, E2EE P2P, ऑफलाइन वॉइस AI, प्रिंटर, 24 भाषाओं की JSON फाइलें)।
4. **`presentation/`**: स्क्रीन, बटन, माइक UI, और Accessibility Drawer।

---

### 2. टेक-स्टैक और ब्लैक-बॉक्स पैकेजिंग

| हिस्सा | चुनी गई टेक्नोलॉजी | क्यों चुनी गई (सरल कारण) |
| :--- | :--- | :--- |
| **Windows Desktop App** | **.NET 10 (LTS) — WPF / WinUI 3 (Single-File `.exe`)** | सबसे नया LTS, तेज़ स्पीड, सिंगल ऑबफस्केटेड `.exe` (कोई खुली `.dll`/`.sql` फाइल नहीं), और स्क्रीन रीडर के लिए मजबूत सपोर्ट। |
| **Android Mobile App** | **Kotlin + Jetpack Compose** | Android का सबसे मजबूत नेटिव स्टैक—Device Admin लॉक, TalkBack स्क्रीन रीडर और Bluetooth/USB-OTG के लिए बेस्ट। |
| **`.hdbx` वॉल्ट इंजन** | **SQLCipher (AES-256-CBC + HMAC-SHA512 TDE)** | भरोसेमंद एन्क्रिप्टेड डेटाबेस। फाइल `.hdbx` नाम से हार्डवेयर लॉक के साथ सेव होती है। |
| **ऑफलाइन वॉइस AI** | **Silero VAD + Sherpa-ONNX / Quantized Whisper** | 100% फ़ोन/PC पर चलता है (< 2 सेकंड), दुकान का शोर हटाता है और लोकल आइटम/ग्राहक नाम खुद सीखता है। |
| **ऑफलाइन बोलकर पुष्टि (TTS)** | **Android Offline TTS / Windows SAPI5** | एंट्री सेव होने पर बोलकर बताता है (*"₹500 राहुल के खाते में सेव हुआ"*)। |
| **E2EE P2P सिंक** | **X25519 + AES-256-GCM** | बिना क्लाउड के पेयर्ड डिवाइस के बीच सुरक्षित ट्रांसफर। |
| **प्रिंटिंग** | **Native ESC/POS (58mm/80mm) + A4 PDF** | बिना किसी पेड थर्ड-पार्टी SDK के USB और Bluetooth प्रिंटर सपोर्ट। |

---

### 3. पूरे भारत की 24 भाषाएँ, ऑफलाइन वॉइस पैक्स और GIGW 3.0 एक्सेसिबिलिटी

#### क. 24-भाषा UI (`en`, `hi`, `mwr`, `ur` RTL + 22 8वीं अनुसूची की भाषाएँ)
* **सभी 24 भाषाएँ:** English (`en`), हिंदी (`hi`), मारवाड़ी (`mwr`), उर्दू (`ur` दाएँ-से-बाएँ `RTL` लेआउट सहित) और संविधान की 8वीं अनुसूची की बाकी सभी भाषाएँ (`as`, `bn`, `brx`, `doi`, `gu`, `kn`, `kok`, `ks`, `mai`, `ml`, `mni`, `mr`, `ne`, `or`, `pa`, `sa`, `sat`, `sd`, `ta`, `te`)।
* **ऑफलाइन वॉइस पैक्स:** ऐप में डिफ़ॉल्ट **Hindi + Hinglish + English** पैक पहले से रहेगा। बाकी क्षेत्रीय भाषाओं (मारवाड़ी, गुजराती, मराठी, तमिल, तेलुगु, बंगाली, पंजाबी, MP, छत्तीसगढ़ी आदि) का ऑफलाइन वॉइस पैक एक बार लोड करने पर हमेशा बिना इंटरनेट काम करेगा।

> **आसान उदाहरण:**  
> बीकानेर का दुकानदार स्क्रीन के लिए **मारवाड़ी (`mwr`)** चुनता है और बोलता है *"राहुल ने 500 री चाय उधार लिख दे"*। सिस्टम अपने आप ग्राहक = `राहुल`, आइटम = `चाय`, रकम = `₹500`, प्रकार = `उधार बिक्री` भर देता है।

#### ख. GIGW 3.0 / WCAG 2.1 AA एक्सेसिबिलिटी (दृष्टिबाधित यूज़र्स के लिए)
* **स्क्रीन रीडर सपोर्ट:** Android पर **TalkBack** और Windows (`.NET 10`) पर **Narrator / NVDA** के लिए हर बटन, रकम, गल्ला बैलेंस और एरर की स्पष्ट वॉइस लेबलिंग और पूरा कीबोर्ड नेविगेशन।
* **Accessibility Drawer:** एक-टैप ड्रॉअर जिसमें **High Contrast / Dark Mode**, **Invert Colors**, **बड़े अक्षर (`A−` / `A` / `A+`)**, **बड़े बटन/कर्सर**, **Reduce Motion**, और **Voice-Guided Mode (ऑटो बोलकर पढ़ना)** मिलेगा।

> **आसान उदाहरण:**  
> एक दृष्टिबाधित व्यापारी **TalkBack + Voice-Guided Mode** ऑन करके सिर्फ़ बड़ा माइक बटन दबाता है और बोलता है *"नकद बिक्री 200 रुपये चीनी"*। स्क्रीन रीडर बोलकर प्रीव्यू सुनाता है और सेव करते ही बताता है *"सेव हो गया। आज का गल्ला 4,200 रुपये है।"*

---

### 4. तिजोरी (`.hdbx`) सुरक्षा, एंटी-रैनसमवेयर और स्टाफ कंट्रोल

1. **हार्डवेयर लॉक और `Recovery_Key.txt`:** वॉल्ट बनते ही तुरंत 24-शब्दों की `Recovery_Key.txt` डाउनलोड होती है जिसे मालिक USB में सुरक्षित रख सकता है।
2. **Windows `SYSTEM` ACL और 1-सेकंड रिकवरी:** गार्ड सर्विस `.hdbx` को लॉक रखती है ताकि कोई वायरस फाइल का नाम न बदल सके; गड़बड़ी पर शैडो स्नैपशॉट से **1 सेकंड में ऑटो-रिकवरी** होती है।
3. **Android Device Admin और क्रिप्टो-वाइप:** पेंडिंग डेटा रहने तक स्टाफ ऐप **Uninstall / Clear Data** नहीं कर सकता। स्टाफ हटाने पर पहले अनिवार्य सिंक और फिर लोकल कैश क्रिप्टो-वाइप होता है।
4. **ऑटो-मिडनाइट डे-लॉक (`11:59 PM`):** रात 11:59 बजे पिछला दिन लॉक (`IsLocked = 1`) हो जाता है। पुरानी गलती सिर्फ़ आज की तारीख में **Adjustment / Wapsi** एंट्री से सुधारी जा सकती है।

---

### 5. 10-टेबल `.hdbx` डेटाबेस डिज़ाइन (सरल सारांश)

ऊपर Part A (Section 5) में दिया गया SQL स्कीमा सभी 10 टेबल्स को आसान और सीधे नामों से परिभाषित करता है:
1. **`AppUser`**: मालिक और स्टाफ के अकाउंट, PIN हैश, भाषा (`PreferredLocale`) और रोल (`OWNER`/`STAFF`)।
2. **`UserDevice`**: पेयर्ड मोबाइल व Windows PC की जानकारी और E2EE पब्लिक की।
3. **`Customer`**: ग्राहकों के नाम, फ़ोन और लाइव **`UdhaarBalance`**।
4. **`Supplier`**: सप्लायर की जानकारी (खरीद से जुड़ा डेटा स्टाफ से छुपा रहता है)।
5. **`Item`**: सामान/सर्विस का नाम और उसके क्षेत्रीय नाम (`AliasesJson`, जैसे `["chini","sugar","shakkar"]`)।
6. **`ItemRateHistory`**: प्रति आइटम पिछले 10 लेन-देन के भाव (फिक्स्ड रेट की बाध्यता नहीं)।
7. **`Bill`**: बिक्री, खरीद, खर्चा, गल्ला Cash In/Out और Adjustment — `IsLocked` व सॉफ्ट-डिलीट `IsActive` के साथ।
8. **`BillItem`**: बिल के अंदर के सामान, मात्रा, यूनिट और भाव।
9. **`ActivityLog`**: हर बदलाव, डिलीट, डे-लॉक और USB इम्पोर्ट का पक्का रिकॉर्ड।
10. **`SyncQueue`**: ऑफलाइन में जमा सिंक पैकेट्स, जिन्हें सही क्रम (`LogicalClock` + `DeviceId`) से भेजा जाता है।

* **Hot/Cold आर्काइविंग:** 5–10 साल पुराने बंद खातों को अलग Read-Only Cold `.hdbx` में रखकर और उधार बैलेंस आगे ले जाकर हर रिपोर्ट को **1 सेकंड से कम** में चलाया जाता है।

---

### 6. Local IPC, E2EE P2P सिंक और 7 एरर स्टेट्स

* **Zero Open Ports:** Windows पर **Named Pipes** और Android पर **LocalSocket/Binder** का उपयोग होगा—कोई खुला `localhost` HTTP पोर्ट नहीं।
* **Drive-By और E2EE P2P सिंक:** दुकान के अंदर Bluetooth/Wi-Fi Direct (1–2 सेकंड); दुकान के बाहर पेयर्ड डिवाइस के बीच डायरेक्ट E2EE P2P टनल; और बिना स्टाफ PIN के USB `Admin Force-Pull` (`.deltapart1`/`.deltapart2`)।
* **7 ऑफलाइन एरर स्टेट्स:** `NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING` (अगर कोई तारीख पीछे करके डे-लॉक को धोखा देने की कोशिश करे), और `BACKUP_PENDING` (7-दिन USB बैकअप रिमाइंडर)।

---

## Sign-Off Block (`PrathamNidhi-ARCH-SIGN-v1.0.0`)

| Role | Name / Title | Approval ID | Date |
| :--- | :--- | :--- | :--- |
| **Technical Lead / Architect** | System Architect | `APPROVED-TL-PrathamNidhi-ARCH-v1.0.0` | 12-Dec-2026 |
| **QA & Security Auditor** | Audit & Compliance Lead | `APPROVED-QA-PrathamNidhi-ARCH-v1.0.0` | 12-Dec-2026 |
| **Product Owner** | Shop Sponsor | `PENDING-PO-REVIEW` | 12-Dec-2026 |
