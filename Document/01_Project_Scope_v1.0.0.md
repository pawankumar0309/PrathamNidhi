# 01_Project_Scope_v1.0.0.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Tagline (English):** *Smart & Fast Voice AI — 100% Offline, 100% Secure, Your Data Stays Only With You.*  
**Tagline (Hindi):** *स्मार्ट और तेज़ वॉइस AI — 100% ऑफलाइन, 100% सुरक्षित, आपका डेटा सिर्फ़ आपके पास।*  
**Document ID:** `PrathamNidhi-DOC-01-SCOPE`  
**Version:** `v1.0.0 (Final Audit-Ready Baseline)`  
**Effective Date:** 27-Nov-2026  
**Compliance / Audit Status:** Locked & Verified  

---

## What is `PrathamNidhi`? / `PrathamNidhi` क्या है? (Executive Product Summary)

* **English Overview:**  
  `PrathamNidhi` is a 100% offline-first, smart and fast Voice AI daily business accounting (*hisab-kitab*), cash drawer (*galla*), and credit (*udhaar*) management system designed for every type of Indian business—from small street stalls (tea, snacks, salons, kirana, bakeries) to wholesale mandi traders. It runs without internet or electricity interruptions, understands regional Indian dialects (Hinglish, Hindi, Marwari, MP, Chhattisgarhi), protects every rupee inside a hardware-bound anti-ransomware vault (`.hdbx`), prevents staff back-dating or unauthorized app uninstallation, and guarantees **Zero Data Tracking and Zero External Data Leakage ("Your Data Stays Only With You")**. Hybrid Multi-Device Architecture: Owner can start 100% on Android Mobile, pair Windows .exe anytime. Encrypted USB backup + 7-day nudge included.

* **हिंदी परिचय:**  
  `PrathamNidhi` (प्रथम निधि) हर छोटे-बड़े भारतीय व्यापारी (चाय की टपरी, सैलून/पार्लर, किराना, बेकरी, हार्डवेयर से लेकर थोक मंडी तक) के लिए बनाया गया एक 100% ऑफलाइन-फर्स्ट, स्मार्ट और तेज़ वॉइस AI आधारित दैनिक हिसाब-किताब, गल्ला (`Cash-in-Hand`) और उधार प्रबंधन सिस्टम है। यह बिना इंटरनेट और बिना बिजली रुके काम करता है, हिंग्लिश सहित क्षेत्रीय बोलियों (मारवाड़ी, म.प्र., छत्तीसगढ़ी) को समझता है, पूरे डेटा को हार्डवेयर-लॉक्ड एंटी-रैनसमवेयर तिजोरी (`.hdbx`) में सुरक्षित रखता है, स्टाफ द्वारा बैक-डेटिंग या बिना सिंक किए ऐप अनइंस्टॉल करने से रोकता है, और **100% ज़िरो डेटा ट्रैकिंग व बाहरी लीकेज से मुक्ति ("आपका डेटा सिर्फ़ आपके पास")** की गारंटी देता है। हाइब्रिड मल्टी-डिवाइस आर्किटेक्चर के तहत मालिक 100% Android मोबाइल से शुरुआत कर सकता है और कभी भी Windows `.exe` से पेयर कर सकता है (एन्क्रिप्टेड USB बैकअप और 7-दिन रिमाइंडर सहित)।

---

## Master Version History & Audit Trail (संस्करण इतिहास)

| Version | Date | Stage Suffix | Author | Summary of Changes & Audit Justification | Approval Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `v0.1.0` | 26-Nov-2026 | `DRAFT-INIT` | Project Lead | Initial scope definition for `PrathamNidhi`: Universal shop voice billing, offline storage, and basic owner reports. | Superseded |
| `v0.2.0` | 26-Nov-2026 | `DRAFT-SYNC` | Project Lead | Added date-wise incremental delta export/import (`Part 1, Part 2`) and import audit range logs in `PrathamNidhi`. | Superseded |
| `v0.3.0` | 26-Nov-2026 | `DRAFT-SEC` | Project Lead | Replaced open `.mdf`/`.db` with hardware-bound `.hdbx` vault, anti-ransomware ACL lock, and black-box packaging in `PrathamNidhi`. | Superseded |
| `v0.4.0` | 26-Nov-2026 | `DRAFT-OPS` | Project Lead | Added Auto-Midnight Day-Lock (`11:59 PM`), back-date prevention, and current-date traceable adjustment entries in `PrathamNidhi`. | Superseded |
| `v0.5.0` | 26-Nov-2026 | `DRAFT-MOB` | Project Lead | Added opportunistic drive-by Bluetooth/Wi-Fi Direct sync, dual-path push, and pending-data app uninstall lock in `PrathamNidhi`. | Superseded |
| `v1.0.0` | 27-Nov-2026 | `FINAL-BASE` | Project Lead | **Final Audit Baseline (`PrathamNidhi`):** Locked official name `PrathamNidhi` (zero abbreviations), finalized bilingual tagline (*Smart & Fast Voice AI — 100% Offline, 100% Secure, Your Data Stays Only With You*), added Product Overview, Zero-Data-Tracking clause, flexible accounting years, and 5–10 yr sub-second reporting. **v1.0.0 is audit-ready baseline; all subsequent work moves to Step 2 (BRD) and Step 3 (SRS) as documented.** | **APPROVED** |

---

## PART A: ENGLISH SPECIFICATION (`PrathamNidhi-SCOPE-EN-v1.0.0`)

### 1. AS-IS (`ASIS-EN`: Current Operational Challenges)
* **Paper & Register Dependency:** Small retail businesses (tea stalls, salons, kirana, hardware, bakeries) and wholesale mandi traders rely on loose paper slips (*kachchi parchi*) or manual registers.
* **Typing Friction in Crowded Environments:** Typing entries on mobile or PC is slow and error-prone during peak rush hours, noisy shop floors, or hands-busy tasks.
* **Lack of Real-Time Financial Visibility:** Shop owners lack instant clarity on pending customer credit (*udhaar*), expected physical drawer cash (`Cash-in-Hand`), and net profit (`Sales - Purchases - Expenses`).
* **Power Cut & Internet Outage Downtime:** Standard billing systems stall during electricity outages or zero-internet conditions.
* **Data Theft, Back-Date Manipulation, Ransomware & Vendor Spying:** Exposed local database files (`.mdf` / `.db`) are vulnerable to ransomware extension-lock attacks; staff may back-date entries when the owner is away or uninstall the app to erase un-synced collections; and conventional apps silently track or harvest merchant business data on external servers. `PrathamNidhi` addresses these with hybrid architecture, offline-first, E2EE sync.

### 2. TO-BE (`TOBE-EN`: Proposed Future State with `PrathamNidhi`)
* **Universal Any-Shop Auto-Learn System:** `PrathamNidhi` works out-of-the-box for any business type without pre-configured rate lists; it automatically learns new items, services, customers, and suppliers during daily entry.
* **All-India Regional Dialect & Broken-Sentence AI:** `PrathamNidhi` transcribes and parses Hinglish, Hindi, Marwari (Bikaner), MP (Malwi/Bundeli), and Chhattisgarhi accents—including hesitant or fragmented sentences—into a live editable screen preview with **Direct Save**.
* **Save First, Print On-Demand:** Saving updates the live ledger list immediately without auto-printing; receipts print only on explicit **Print** button tap or voice command (*"Print karo"*).
* **100% Offline-First + Dual-Path & Drive-By Auto-Sync:** `PrathamNidhi` operates uninterrupted without electricity or internet using local encrypted `.hdbx` vaults. Pending staff entries sync silently without duplicates via opportunistic Bluetooth/Wi-Fi Direct (even while passing outside the shop on a bike), encrypted mobile-data peer relay, or USB/pen-drive date-wise delta files.
* **Zero Data Tracking & 100% Owner Data Sovereignty ("Your Data Stays Only With You"):** `PrathamNidhi` enforces strictly zero telemetry, zero analytics tracking, zero third-party SDKs, and zero vendor/developer/external-device access—the shop owner is the sole custodian and cryptographic key-holder of their business data.
* **Auto-Lock Governance, Traceable Adjustments & Zero-Loss Handover:** Past dates auto-lock at midnight; older corrections happen strictly via traceable current-date adjustment entries; staff cannot uninstall `PrathamNidhi` while pending entries exist; and `PrathamNidhi` runs inside a black-box, anti-ransomware `.hdbx` vault supporting 5–10 years of sub-second reporting.

### 3. In-Scope (`INSCOPE-EN`: Phase 1 Deliverables for `PrathamNidhi`)

* **A. Onboarding, Roles & Staff Lifecycle Security (`PrathamNidhi-SEC-STAFF-EN`):**
  * Owner Master PIN, shop profile setup, staff/munim account creation, mandatory Owner device-pairing approval, and optional speaker voiceprint verification with keyboard PIN fallback.
  * Strict role isolation (Owner vs. Staff kiosk mode) enforced at field level inside `.hdbx`, hiding purchase rates, profit dashboards, and audit logs from staff.
  * Android Device Admin lock blocking `PrathamNidhi` app **Uninstall** and **Clear Data** while un-synced entries exist; staff deactivation enforces mandatory handover sync followed by instant auto-logout and local cache crypto-wipe while preserving all historical data on the Owner's system.

* **B. All-India Voice Engine & Smart Entry Workflows (`PrathamNidhi-VOX-ENTRY-EN`):**
  * Single-tap mic with offline near-field noise cancellation (VAD) and shop-specific custom vocabulary learning.
  * **24-Language All-India UI & GIGW 3.0 Accessibility:** Supports 24 UI languages (`en`, `hi`, `mwr` Marwari, `ur` RTL, plus all 22 8th-Schedule Indian languages) with modular offline voice packs, plus full GIGW 3.0 / WCAG 2.1 AA accessibility (TalkBack / Windows Narrator / NVDA screen readers, High Contrast, `A−/A/A+` font scaling, and Voice-Guided TTS readout).
  * 3-in-1 entry (**Sale/Bikri**, **Purchase/Kharid**, **Expense/Kharcha**) with dynamic live rate entry (no fixed prices), smart item/unit/rate-history auto-learn (`ItemRateHistory` tracking last 10 transactions per item), and **Galla Cash In/Out** tracking without stock enforcement or customer credit limit blocks.
  * **Auto-Midnight Day-Lock, Back-Date Prevention & Traceable Adjustments:** Staff can edit or delete only **Current Date** entries until the nightly Auto-Lock cutoff (default `11:59 PM`), preserved via soft-delete (`IsActive = 0`) and encrypted audit logs. Past dates freeze automatically at midnight even when the Owner is away; back-date entries remain strictly blocked, and past corrections are recorded solely via current-date **Adjustment / Wapsi** entries linked to the original bill reference.

* **C. Offline Resilience & Smart Data Sync (`PrathamNidhi-SYNC-OFF-EN`):**
  * Uninterrupted local `.hdbx` recording during power cuts or field work, backed by an offline sync time-lock on staff devices, an un-synced time-gap indicator on the Owner's dashboard, and 7 consistent offline-friendly error states (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`).
  * **Offline-First Core + Direct E2EE P2P Tunnel:** In-shop syncs locally via Wi-Fi Hotspot / Wi-Fi Direct / Bluetooth (1–2 sec drive-by burst) with zero internet usage; outside-shop syncs via Direct End-to-End Encrypted (E2EE) Peer-to-Peer (P2P) Tunnel (WebRTC / Tailscale-style encrypted mesh) directly between paired devices over mobile data/Wi-Fi, plus USB `Admin Force-Pull` and date-wise incremental delta export/import (`Part 1, Part 2`). **Zero data is ever stored on or routed through any company/third-party cloud server.** Queues changes locally if internet drops and auto-syncs when reconnected.

* **D. Owner Business Analytics & Flexible Accounting Year (`PrathamNidhi-DASH-FIN-EN`):**
  * Live Galla (`Cash-in-Hand`), Net Profit (`Total Sales - Total Purchases - Total Expenses`), MoM/YoY item/service sales comparison, aging-wise udhaar recovery sheet, Thermal (58mm/80mm) + A4 PDF printing, and deleted/adjustment/import audit logs.
  * Historical purchase/sale item records stored cleanly in `.hdbx` for v2.0 smart trend reports (no v1.0 stock blocking), plus flexible accounting year configuration (`1 Apr–31 Mar` default, `1 January – 31 December`, or `Custom/Diwali`) with automatic year-end udhaar carry-forward and Hot/Cold vault archiving ensuring sub-second reports across 5–10 years of data.

* **E. Unbreakable Vault Security, Black-Box Packaging & Zero Tracking (`PrathamNidhi-VAULT-PRIV-EN`):**
  * **Zero Exposed `.mdf` / `.db` Files:** All `PrathamNidhi` data resides inside a hardware-bound encrypted `.hdbx` vault with Transparent Data Encryption (TDE)—preventing file copying or mounting on external systems.
  * **Anti-Ransomware & Extension-Lock Shield:** Windows `SYSTEM`-level ACL locks and a protected guard service block any ransomware or external process from renaming extensions (e.g., `.locked`), encrypting, or deleting `PrathamNidhi` data files, backed by 1-second auto-recovery from append-only read-only shadow snapshots.
  * **Black-Box Packaging & 10-Table `.hdbx` Schema:** `PrathamNidhi` is packaged as a single obfuscated native binary with no exposed `.dll`, `.sql`, or open config files, masked internal service names, and anti-decompiler/anti-debugging protection. All data is stored across 10 core `.hdbx` tables (`AppUser`, `UserDevice`, `Customer` with `UdhaarBalance`, `Supplier`, `Item`, `ItemRateHistory`, `Bill`, `BillItem`, `ActivityLog`, `SyncQueue` with deterministic timestamp + device ID ordering), with immediate `Recovery_Key.txt` generation at init and encrypted USB backup + 7-day nudge.
  * **Zero Business-Data Tracking & 100% Data Ownership ("Your Data Stays Only With You"):** `PrathamNidhi` transfers **0 KB of shop accounting data** (no bills, customers, udhaar, galla, or shop identity ever leave the device). Only an optional, non-blocking background heartbeat (`anonymousInstallId`, `platform`, `version`) when internet is available may report aggregate install/online counts and fetch a non-intrusive SuperAdmin notice/announcement strip without interrupting offline billing.

### 4. Out-of-Scope (`OUTSCOPE-EN`: Excluded from `PrathamNidhi` Phase 1)
* Cloud/internet database hosting or remote web portal access.
* Automated WhatsApp, SMS, or Email payment reminders.
* GST return filing (`GSTR-1/2B/3B`) and E-Way Bill generation.
* Online payment gateway or UPI QR auto-reconciliation.
* Customer credit limit enforcement or billing blocks, and multi-shop consolidated reporting (single shop/vault per v1.0 installation).

---
---

## PART B: हिंदी विनिर्देश (`PrathamNidhi-SCOPE-HI-v1.0.0`)

### 1. AS-IS (`ASIS-HI`: वर्तमान समस्याएं और चुनौतियां)
* **कच्ची पर्ची और रजिस्टर पर निर्भरता:** छोटे दुकानदार (चाय की टपरी, सैलून/पार्लर, किराना, हार्डवेयर, बेकरी) और थोक मंडी व्यापारी रोज़मर्रा का हिसाब कच्ची पर्ची या कॉपी-रजिस्टर में लिखते हैं।
* **भीड़ और शोर में टाइपिंग की मुश्किल:** दुकान पर ग्राहकों की भीड़, मंडी के शोर-शराबे या काम करते समय मोबाइल या कंप्यूटर पर टाइप करना कठिन और धीमा होता है।
* **उधार, गल्ला और असली मुनाफे की अस्पष्टता:** किस ग्राहक पर कितना पुराना उधार बाकी है, शाम को गल्ले (`Cash-in-Hand`) में कितना नकद होना चाहिए, और कुल बिक्री में से खरीद व खर्च घटाकर असली बचत (`Net Profit`) कितनी हुई—इसका तुरंत सटीक पता नहीं चलता।
* **बिजली कटने और इंटरनेट न होने पर काम रुकना:** लाइट जाने या इंटरनेट बंद होने पर सामान्य बिलिंग सिस्टम काम करना बंद कर देते हैं।
* **डेटा चोरी, बैक-डेटिंग हेराफेरी, रैनसमवेयर और बाहरी ट्रैकिंग का खतरा:** सामान्य लोकल डेटाबेस फाइलें (`.mdf` / `.db`) रैनसमवेयर वायरस (एक्सटेंशन लॉक) से खराब हो सकती हैं; मालिक के बाहर जाने पर कर्मचारी पुरानी तारीखों में हेराफेरी कर सकता है या ऐप अनइंस्टॉल करके पेंडिंग हिसाब गायब कर सकता है; और सामान्य ऐप्स बाहरी सर्वर पर व्यापारी के लेन-देन की गोपनीय जानकारी ट्रैक करते हैं।

### 2. TO-BE (`TOBE-HI`: `PrathamNidhi` के साथ प्रस्तावित समाधान)
* **यूनिवर्सल एनी-शॉप स्मार्ट ऑटो-सेव:** `PrathamNidhi` बिना किसी पूर्व रेट-लिस्ट या कठिन सेटअप के किसी भी प्रकार की दुकान में बोलकर या टच से एंट्री करता है; सिस्टम नए आइटम, सर्विस, ग्राहक और सप्लायर को अपने आप सीखकर मास्टर लिस्ट में जोड़ता है।
* **ऑल-इंडिया रीजनल बोली और टूटे-फूटे वाक्य की समझ:** `PrathamNidhi` हिंग्लिश, हिंदी, बीकानेर/मारवाड़ी, म.प्र. (मालवी/बुंदेली) और छत्तीसगढ़ी लहजे व अधूरे वाक्यों को भी सटीक रूप से समझकर स्क्रीन पर लाइव फॉर्म भरता है, जहां 1-टैप एडिट के बाद **Direct Save** होता है।
* **Save First, Print On-Demand:** एंट्री सेव होते ही तुरंत नीचे की सूची में दिखेगी; प्रिंट केवल यूज़र द्वारा **Print** बटन दबाने या *"Print karo"* बोलने पर ही निकलेगा।
* **100% ऑफलाइन-फर्स्ट + डुअल-पाथ और ड्राइव-बाय ऑटो-सिंक:** बिना बिजली और बिना इंटरनेट के मोबाइल व पीसी अपने एन्क्रिप्टेड वॉल्ट (`.hdbx`) में काम करेंगे। जैसे ही स्टाफ दुकान के बाहर से बाइक/पैदल गुजरेगा (Bluetooth / Wi-Fi Direct) या मोबाइल इंटरनेट ऑन करेगा, या USB केबल/पेन ड्राइव से डेट-वाइज़ बैकअप जोड़ेगा, सारा डेटा बिना डुप्लीकेट बने मालिक के `PrathamNidhi` सिस्टम में सिंक हो जाएगा।
* **ज़िरो डेटा ट्रैकिंग — "आपका डेटा सिर्फ़ आपके पास":** `PrathamNidhi` में कोई छिपी हुई ट्रैकिंग, टेलीमेट्री या थर्ड-पार्टी डेटा संग्रह नहीं होगा; न सॉफ्टवेयर बनाने वाली कंपनी, न कोई अनपेयर्ड बाहरी डिवाइस और न ही कोई बाहरी सर्वर आपके व्यापार, ग्राहकों या गल्ले का डेटा देख या पढ़ सकेगा।
* **ऑटो-लॉक सुरक्षा, ट्रेसेबल एडजस्टमेंट और जीरो-लॉस हैंडओवर:** हर रात पिछला दिन अपने आप लॉक होगा, पुरानी गलती का सुधार केवल आज की तारीख में ट्रेसेबल एडजस्टमेंट एंट्री से होगा, पेंडिंग डेटा रहने तक `PrathamNidhi` ऐप अनइंस्टॉल लॉक रहेगा, और ब्लैक-बॉक्स एंटी-रैनसमवेयर `.hdbx` वॉल्ट 5–10 साल तक सुपर-फास्ट रिपोर्टिंग देगा।

### 3. In-Scope (`INSCOPE-HI`: `PrathamNidhi` Phase 1 डिलिवरेबल्स)

* **A. ऑनबोर्डिंग, रोल्स और स्टाफ लाइफसाइकिल सुरक्षा (`PrathamNidhi-SEC-STAFF-HI`):**
  * मालिक का मास्टर PIN, दुकान सेटअप, स्टाफ/मुनीम अकाउंट बनाना, नए डिवाइस की अनिवार्य मालिक स्वीकृति और वैकल्पिक वॉइसप्रिंट लॉक (PIN फॉलबैक सहित)।
  * सख्त रोल-आधारित गोपनीयता (Owner बनाम Staff कियोस्क मोड) जो `.hdbx` में फ़ील्ड-लेवल पर लागू होगी—स्टाफ को खरीद भाव, मुनाफा डैशबोर्ड और ऑडिट लॉग्स नहीं दिखेंगे।
  * जब तक पेंडिंग एंट्री बाकी है, Android Device Admin लॉक से `PrathamNidhi` ऐप **Uninstall** और **Clear Data** ब्लॉक रहेगा; स्टाफ को हटाने पर पहले अनिवार्य हैंडओवर सिंक होगा और फिर तुरंत ऑटो-लॉगआउट व लोकल कैश क्रिप्टो-वाइप होगा (जबकि मालिक के सिस्टम में पुराना रिकॉर्ड सुरक्षित रहेगा)।

* **B. ऑल-इंडिया वॉइस इंजन और स्मार्ट एंट्री वर्कफ़्लो (`PrathamNidhi-VOX-ENTRY-HI`):**
  * सिंगल-टैप माइक, ऑफलाइन नियर-फील्ड नॉइज़ सप्रेशन (VAD) और दुकान की कस्टम डिक्शनरी लर्निंग।
  * **24-भाषा ऑल-इंडिया UI और GIGW 3.0 एक्सेसिबिलिटी:** 24 UI भाषाएँ (`en`, `hi`, `mwr` मारवाड़ी, `ur` RTL सहित सभी 22 संविधान की 8वीं अनुसूची की भाषाएँ) और ऑफलाइन वॉइस पैक्स, साथ ही दृष्टिबाधित यूज़र्स के लिए पूरा GIGW 3.0 / स्क्रीन रीडर (TalkBack, Narrator, NVDA), हाई कॉन्ट्रास्ट, बड़े अक्षर (`A−/A/A+`) और बोलकर पुष्टि (Voice-Guided TTS) सपोर्ट।
  * 3-in-1 एंट्री (**बिक्री/Sale**, **खरीद/Purchase** सप्लायर नाम, आइटम विवरण और कुल राशि सहित — डायनामिक लाइव रेट, बिना किसी फिक्स्ड रेट या सख्त स्टॉक ब्लॉकिंग के, `ItemRateHistory` में प्रति आइटम अंतिम 10 लेन-देन के साथ स्मार्ट ऑटो-लर्न, **खर्चा/Expense**) और **गल्ला Cash In/Out** ट्रैकिंग (बिना क्रेडिट-लिमिट ब्लॉक के)।
  * **ऑटो-मिडनाइट डे-लॉक, बैक-डेट रोक और ट्रेसेबल एडजस्टमेंट:** स्टाफ केवल **चालू दिन (Current Date)** की एंट्रियों को रात के ऑटो-लॉक समय (default `11:59 PM`) तक सुधार या डिलीट कर सकेगा (जो सॉफ्ट-डिलीट `IsActive = 0` और ऑडिट लॉग में सुरक्षित रहेगा)। मालिक के बाहर रहने पर भी मध्यरात्रि को पिछला दिन अपने आप लॉक हो जाएगा; बैक-डेट एंट्री पूरी तरह ब्लॉक रहेगी और पुरानी तारीख के सुधार केवल आज की तारीख में मूल बिल के रेफरेंस के साथ **Adjustment / Wapsi** एंट्री से होंगे।

* **C. ऑफलाइन रेजिलिएंस और स्मार्ट सिंक (`PrathamNidhi-SYNC-OFF-HI`):**
  * बिजली कटने पर निर्बाध लोकल `.hdbx` स्टोरेज, स्टाफ ऑफलाइन सिंक टाइम-लॉक, मालिक के डैशबोर्ड पर अनसिंक्ड टाइम-गैप इंडिकेटर और 7 स्पष्ट ऑफलाइन एरर स्टेट्स (`NO_CONNECTIVITY`, `SYNC_FAILED`, `CONFLICT_DETECTED`, `VAULT_LOCKED`, `PIN_FAILED`, `CLOCK_TAMPERING`, `BACKUP_PENDING`)।
  * दुकान के अंदर Wi-Fi Hotspot / Wi-Fi Direct / Bluetooth (1–2 सेकंड ड्राइव-बाय सिंक, शून्य इंटरनेट), दुकान के बाहर पेयर्ड डिवाइस के बीच डायरेक्ट **E2EE P2P Tunnel** (WebRTC / Tailscale-स्टाइल एन्क्रिप्टेड मेश, बिना किसी क्लाउड सर्वर के), बिना स्टाफ PIN के USB `Admin Force-Pull` और डेट-वाइज़ इंक्रीमेंटल डेल्टा एक्सपोर्ट/इम्पोर्ट (`Part 1, Part 2`) व इम्पोर्ट रेंज ऑडिट लॉग।

* **D. मालिक का बिज़नेस डैशबोर्ड और अकाउंटिंग वर्ष (`PrathamNidhi-DASH-FIN-HI`):**
  * लाइव गल्ला (`Cash-in-Hand`), असली मुनाफा (`Net Profit = कुल बिक्री - कुल खरीद - कुल खर्चा`), MoM/YoY आइटम बिक्री तुलना, Aging-wise उधार वसूली शीट, थर्मल (58mm/80mm) + A4 PDF प्रिंटिंग और डिलीटेड/एडजस्टमेंट/इम्पोर्ट ऑडिट लॉग्स।
  * v2.0 स्मार्ट रिपोर्ट्स के लिए आइटम-वाइज़ डेटा की सुरक्षित रिकॉर्डिंग (v1.0 में सख्त स्टॉक रोक नहीं), फ्लेक्सिबल अकाउंटिंग वर्ष (**1 अप्रैल – 31 मार्च Default**, **1 जनवरी – 31 दिसंबर**, या **कस्टम / दीपावली मुहूर्त तिथि**), साल के अंत में उधार बैलेंस का ऑटोमैटिक कैरी-फॉरवर्ड और 5–10 साल के डेटा के लिए Hot/Cold वॉल्ट आर्काइविंग।

* **E. अनब्रेकेबल वॉल्ट सिक्योरिटी, ब्लैक-बॉक्स पैकेजिंग और ज़िरो ट्रैकिंग (`PrathamNidhi-VAULT-PRIV-HI`):**
  * **कोई खुली `.mdf` / `.db` फाइल नहीं और 10-टेबल `.hdbx` स्कीमा:** `PrathamNidhi` का पूरा डेटा हार्डवेयर-बाउंड एन्क्रिप्शन की (Key) और TDE के साथ प्रोप्राइटरी 10-टेबल `.hdbx` (`AppUser`, `UserDevice`, `Customer`, `Supplier`, `Item`, `ItemRateHistory`, `Bill`, `BillItem`, `ActivityLog`, `SyncQueue`) में सुरक्षित रहेगा—शुरू होते ही `Recovery_Key.txt` ऑटो-सेव होगी और 7-दिन के रिमाइंडर के साथ एन्क्रिप्टेड USB/पेन-ड्राइव बैकअप मिलेगा।
  * **एंटी-रैनसमवेयर और एक्सटेंशन-लॉक शील्ड:** Windows `SYSTEM`-लेवल ACL लॉक और प्रोटेक्टेड गार्ड सर्विस से कोई भी रैनसमवेयर वायरस `PrathamNidhi` की डेटा फाइल का एक्सटेंशन बदल (`.locked` जोड़कर), एन्क्रिप्ट या डिलीट नहीं कर पाएगा; गड़बड़ी होने पर Append-Only रीड-ओनली शैडो स्नैपशॉट से 1 सेकंड में ऑटो-रिकवरी होगी।
  * **ब्लैक-बॉक्स पैकेजिंग:** `PrathamNidhi` सिंगल ऑबफस्केटेड नेटिव बाइनरी के रूप में पैक होगा—कोई बाहरी `.dll`/`.sql`/कॉन्फ़िग फाइल नहीं दिखेगी, इंटरनल सर्विस नाम मास्क्ड रहेंगे और एंटी-डीकम्पाइलर/एंटी-डीबगिंग सुरक्षा लागू रहेगी।
  * **ज़िरो बिज़नेस-डेटा ट्रैकिंग और 100% डेटा स्वामित्व ("आपका डेटा सिर्फ़ आपके पास"):** `PrathamNidhi` से दुकान का **0 KB हिसाब-किताब** (कोई बिल, ग्राहक, उधार, गल्ला या दुकान की पहचान) कभी बाहर नहीं जाता। केवल इंटरनेट उपलब्ध होने पर बैकग्राउंड में बिना काम रोके एक अनाम काउंट पिंग (`anonymousInstallId`, `platform`, `version`) कुल/ऑनलाइन यूज़र गिनती और नॉन-इंट्रूसिव SuperAdmin नोटिस/विज्ञापन पट्टी दिखाने के लिए चल सकता है।

### 4. Out-of-Scope (`OUTSCOPE-HI`: `PrathamNidhi` Phase 1 से बाहर)
* क्लाउड/इंटरनेट डेटाबेस होस्टिंग, किसी भी प्रकार का सर्वर स्टोरेज या रिमोट वेब पोर्टल (सारा डेटा केवल लोकल `.hdbx` वॉल्ट और E2EE P2P सिंक में रहेगा)।
* ग्राहकों को स्वचालित WhatsApp, SMS या ईमेल भुगतान रिमाइंडर भेजना।
* GST रिटर्न फाइलिंग (`GSTR-1/2B/3B`) और E-Way Bill जनरेशन।
* ऑनलाइन पेमेंट गेटवे या UPI QR कोड से स्वचालित बैंक मिलान।
* ग्राहकों के लिए क्रेडिट लिमिट ब्लॉक, तथा मल्टी-शॉप कंसोलिडेटेड रिपोर्टिंग (v1.0 में प्रति इंस्टॉलेशन एक दुकान/वॉल्ट)।

---

## Audit Sign-Off Block (`PrathamNidhi-AUDIT-SIGN-v1.0.0`)

| Role | Name / Title | Signature / Approval ID | Date |
| :--- | :--- | :--- | :--- |
| **Product Owner / Sponsor** | Shop Business Sponsor | `APPROVED-PO-PrathamNidhi-v1.0.0` | 27-Nov-2026 |
| **Technical Lead / Architect** | System Architect | `APPROVED-TL-PrathamNidhi-v1.0.0` | 27-Nov-2026 |
| **QA & Security Auditor** | Audit & Compliance Lead | `VERIFIED-QA-PrathamNidhi-v1.0.0` | 27-Nov-2026 |