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
*(Next features — **Phase 6B: Master PIN Login, Day-Lock & Adjustment**, **Phase 6C: Voice Entry & Print** — will be added here with screenshots as each phase completes.)*
