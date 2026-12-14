# PrathamNidhi User Manual (English + Hinglish)

**Version:** `v1.0.0 (Phase 6A)` • **Platform:** Windows `.NET 10 (LTS)`  
**Rule:** Every new feature added to `PrathamNidhi` gets a step-by-step guide, real screenshot, and Self-Check list right here.

---

## Feature 1: Desktop App Launch & Saffron Theme (`Phase 6A`)

![PrathamNidhi Desktop Welcome Screen](./screenshots/01_desktop_home.png)

### English Steps (How to Open & Verify)
1. Build or run `PrathamNidhi.Desktop.exe`:
   `D:\ParthamNidhi\windows\src\PrathamNidhi.Desktop\bin\Release\net10.0-windows\PrathamNidhi.Desktop.exe`
2. You will see the **PrathamNidhi — Smart & Fast Voice AI** window with the Saffron (`#E65100` / `#FF6B00`) title and clean white card layout.
3. Behind the scenes, the app is ready with:
   * **Encrypted `.hdbx` Storage (SQLCipher AES-256)** across all 10 tables (`AppUser`, `UserDevice`, `Customer`, `Supplier`, `Item`, `ItemRateHistory`, `Bill`, `BillItem`, `ActivityLog`, `SyncQueue`).
   * **24-Word `Recovery_Key.txt`** generation on database initialization.
   * **Role Isolation** (Purchase amounts hidden from Staff queries) & **Input Validation** (rejects negative amounts, blank bill numbers, invalid dates).

### Hinglish Steps (Aasaan Bhasha Mein Kaise Chalayein)
1. Sabse pehle `PrathamNidhi.Desktop.exe` open karein (ya terminal se `dotnet run --project windows/src/PrathamNidhi.Desktop` chalayein).
2. Screen par **प्रथम निधि • PrathamNidhi** Saffron theme ke saath khulega (upar di gayi photo jaisa).
3. Is phase mein backend mein yeh sab ready aur tested hai:
   * **Encrypted `.hdbx` Database:** 10 aasaan tables (`Bill`, `BillItem`, `Customer`, `AppUser`, `ActivityLog`, etc.).
   * **Galat Input Guard:** Minus amount, galat date, ya khali bill number save nahi hoga.
   * **Staff Privacy:** Staff ko Purchase bills ka rate/amount nahi dikhega.

### Self-Check Checklist (Khud Kaise Check Karein)
- [ ] **UI Check:** `PrathamNidhi.Desktop.exe` double-click karne par upar wali screenshot jaisi window bina error ke khulti hai.
- [ ] **Automated Test Check:** PowerShell mein `dotnet test D:\ParthamNidhi\windows\PrathamNidhi.slnx --configuration Release` chalayein — **10/10 tests PASS** dikhne chahiye.
- [ ] **Database Check:** `DB Browser (SQLCipher)` se test `.hdbx` file kholne par bina password ke nahi khulti, aur sahi password se 10 tables dikhte hain.

---

## Feature 2: Owner Setup, PIN Login & Day-Lock (`Phase 6B`)

### English Steps
1. Click **Get Started →** on the welcome screen.
2. **First-Time Setup:** Enter **Owner Name** and a **4–8 digit Master PIN**, then click **Create Account & Save Recovery Key**.
   * Your 24-word `Recovery_Key.txt` is automatically saved in `Documents\PrathamNidhi\`. Move it to a safe USB pen-drive.
3. **PIN Login & 5-Try Lock:** On subsequent launches, enter your Master PIN to unlock. Five wrong PIN tries trigger lockout — use your 24-word `Recovery_Key.txt` to unlock.
4. **Day-Lock Guard:** Click **Run Past-Day Lock Check** (or let midnight `11:59 PM` lock past dates automatically). Past bills cannot be edited or deleted directly.

### Hinglish Steps
1. Welcome screen par **Get Started →** (ya **शुरू करें →**) par click karein.
2. **Pehli Baar Setup:** Apna **Owner Name** aur **4–8 ankon ka Master PIN** daal kar **Create Account & Save Recovery Key** dabayein.
   * Aapki 24-shabdon ki `Recovery_Key.txt` apne aap `Documents\PrathamNidhi\` mein save ho jayegi.
3. **PIN Login:** Agli baar kholne par PIN se login karein. 5 baar galat PIN par lockout ho jayega — tab `Recovery_Key.txt` se khol sakte hain.
4. **Day-Lock Guard:** Purani tareekh ke bills lock rehte hain; unmein koi bhi sudhar sirf aaj ki tareekh ki Adjustment entry se hota hai.

### Self-Check Checklist (Phase 6B)
- [ ] **Setup Check:** Pehli baar `Get Started` click karne par Owner Name + PIN form khulta hai aur `Recovery_Key.txt` save hoti hai.
- [ ] **Lockout Check:** 5 baar galat PIN daalne par `Recovery Key` box dikhta hai.
- [ ] **Automated Test Check:** `.\test.ps1` chalane par **15/15 tests PASS** dikhte hain.

---

## Feature 3: 3-in-1 Daily Entries, Cashflow, Receivables & Print (`Phase 6C`)

### English Steps
1. After unlocking with your Master PIN, click **Open Daily Entries & Cashflow →**.
2. **Quick Auto-Fill:** Type or speak (e.g., `Rahul 500 chai udhaar`) and click **Auto-Fill** — the form fills automatically.
3. **Save First:** Review Sale/Purchase/Expense & Cash/Credit, then click **Save Entry**. The top cards (**Cash in Hand**, **Today's Sales**, **Net Profit**, **Pending Credit**) update immediately.
4. **Print On-Demand:** Select any entry from the list on the right and click **Print Receipt** to preview the 58mm/80mm thermal receipt.

### Hinglish Steps
1. Master PIN se kholne ke baad **दैनिक हिसाब और गल्ला खोलें →** par click karein.
2. **Quick Auto-Fill:** Jaise `Rahul 500 chai udhaar` likhein aur **ऑटो-भरें** dabayein — form apne aap bhar jayega.
3. **Save First:** **एंट्री सेव करें** dabayein. Upar ke 4 card (गल्ला नकद, आज की बिक्री, मुनाफा, बाकी उधार) turant update honge.
4. **Print On-Demand:** Zaroorat ho toh list se entry chun kar **रसीद प्रिंट करें** dabayein.

### Self-Check Checklist (Phase 6C)
- [ ] **Cashflow Check:** Cash Sale se `Cash in Hand` badhta hai; Expense se ghatta hai; Udhaar Sale se `Pending Credit` badhta hai.
- [ ] **Automated Test Check:** `.\test.ps1` chalane par **18/18 tests PASS** dikhte hain.

---

## Feature 4: 24 Indian Languages, Urdu RTL & GIGW 3.0 Accessibility (`Phase 6D`)

### English Steps
1. Click the **Language Dropdown** at the top-right to switch across all **24 Indian languages** (including `Marwari` and `Urdu RTL`, which flips the entire layout right-to-left).
2. Click **Accessibility** at the top-right to open the accessibility bar:
   * Use **A+** / **A−** to resize text (`0.85x` to `1.35x`).
   * Toggle **High Contrast** for better readability.

### Hinglish Steps
1. Upar daayein **Language Dropdown** se **24 Bharatiya bhashaon** mein se koi bhi chunein (`Marwari` aur `Urdu RTL` sahit).
2. **Accessibility** button dabakar **A+** / **A−** se akshar bade-chhote karein aur **High Contrast** on/off karein.

### Self-Check Checklist (Phase 6D)
- [ ] **24-Language & RTL Check:** Dropdown mein 24 languages dikhti hain aur `Urdu` chunne par layout Right-to-Left ghoom jata hai.
- [ ] **Automated Test Check:** `.\test.ps1` chalane par **20/20 tests PASS** dikhte hain.

---

## Feature 5: Encrypted Backup, Shadow Recovery & Voice Confirmation (`Phase 6E`)

### English Steps
1. After PIN login, click **Export Encrypted Backup** to save a timestamped encrypted copy inside `Documents\PrathamNidhi\Backups\`.
2. When saving a daily entry, **Voice Confirmation** reads out the confirmation offline using Windows TTS.
3. Behind the scenes, `ShadowSnapshotService` keeps read-only snapshots and `NamedPipeIpcServer` handles local IPC with zero open HTTP ports.

### Hinglish Steps
1. PIN login ke baad **सुरक्षित बैकअप एक्सपोर्ट करें** dabakar encrypted backup copy save karein.
2. Daily entry save karne par **Offline Voice Confirmation** bolkar confirmation sunayega.
3. Automated tests (`.\test.ps1`) se **23/23 tests PASS** verify karein.

---

## Feature 6: Smart Shopkeeper UX, Offline Voice AI, Khata, Staff, Reports & 24 Languages (`Phase 6F`)

### English & Hinglish Steps
1. **PIN & Stay Unlocked (`AuthWorkspaceWindow`):** Setup with **View/Hide** & **Confirm PIN**; check **Keep me unlocked today** to skip repeated PIN entry until you click **Lock**.
2. **Shop Profile (`🏪 Shop`) & Staff (`👥 Staff`):** Set your **Shop Name, Phone, Address** for Thermal/PDF headers; create **Staff PINs** with their own **24-Language** preference (Staff cannot see Net Profit).
3. **Offline Voice AI (`🎤 Speak` / `Ctrl+M`):** Speak or type commands like `"Rahul 500 chai udhaar"`, `"Rahul 500 UPI"`, `"Rahul ne 500 de diya"`, `"Rahul ka hisab"`, `"Report do"`, or `"Khata dikhao"`.
4. **1-Tap Chips, Auto-Complete & Shortcuts:** Use `F1` (Cash), `F2` (UPI), `F3` (Udhaar), `Ctrl+S` (Save), `Ctrl+P` (Print), and live Customer/Item suggestions.
5. **Khata (`📒 Khata`) & Reports (`📊 Reports`):** View pending Udhaar with 1-tap **Mark Jama (Paid)**, and export **Today / Month / Financial Year / Custom** reports to **Excel (CSV)** or **PDF**.
6. **24 Languages & Auto-Sync:** Switch all 24 Indian languages from the top dropdown (`IndicTransliterator` converts customer names across scripts offline); run `.\scripts\sync-i18n.ps1` after adding new keys to `en.json`.

### Self-Check Checklist (Phase 6F)
- [ ] **Automated Test Check:** `.\test.ps1` runs **26/26 tests PASS** (0 warnings, 0 errors).
- [ ] **UI Smoke Check:** `.\run.ps1` launches the Desktop UI cleanly and all buttons have clear icon + text labels.
