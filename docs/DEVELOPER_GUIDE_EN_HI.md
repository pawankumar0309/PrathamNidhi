# PrathamNidhi Developer Guide (English + Hinglish)

**Version:** `v1.0.0` • **Target:** `.NET 10 (LTS)` (1-line upgradeable to `.NET 11`) + `SQLCipher (.hdbx)`

---

## PART A: ENGLISH DEVELOPER GUIDE

### 1. Project Folder Structure (Clean Architecture)
* **`windows/PrathamNidhi.slnx`** — Solution file (`Directory.Build.props` controls `<BaseTargetFramework>net10.0</BaseTargetFramework>`).
* **`windows/src/PrathamNidhi.Core`** — Pure Entities (`AppUser`, `Customer`, `Bill`, `BillItem`), Enums, and Repository Interfaces. **Zero external NuGet packages.**
* **`windows/src/PrathamNidhi.Application`** — Use Cases (`InitDatabaseUseCase`, `SaveBillUseCase`) and input validation.
* **`windows/src/PrathamNidhi.Infrastructure`** — SQLCipher `.hdbx` (`AppDbContext`, `SchemaSql`), Repositories, and `RecoveryKeyService`.
* **`windows/src/PrathamNidhi.Utils`** — Shared helpers (`PinHashHelper` using PBKDF2-SHA256).
* **`windows/src/PrathamNidhi.Desktop`** — `.NET 10` Blazor Hybrid (`WPF + BlazorWebView`) using pure **HTML + CSS (`wwwroot/css/theme.css` Saffron Palette)** and small Razor components (`Components/Home.razor`, `TrustBar.razor`, `FeatureCards.razor`).
* **`windows/tests/PrathamNidhi.Tests`** — Unit, Smoke (`SmokeTests.cs`), and Negative Input Validation (`InputValidationTests.cs`) tests.
* **`database/`** — Dedicated SQL documentation project showing all 10 tables, indexes, and queries.

### 2. Coding Rules (Must Follow Every Time)
1. **Small Files & Functions:** Keep `.cs`/`.xaml` files **<= 150 lines** and helper methods **<= 15–20 lines**.
2. **Input Validation:** Never trust raw UI/voice input—validate strings, `yyyy-MM-dd` dates, and non-negative amounts in `Application`.
3. **Zero Cloud / Zero Tracking:** Never add analytics, telemetry, or HTTP localhost endpoints.
4. **Upgrade `.NET 10` → `.NET 11`:** Edit **only 1 line** (`<BaseTargetFramework>`) in `windows/Directory.Build.props`.
5. **4-Environment `.hdbx` Isolation:** Never mix environments (`AppEnvironmentPaths.GetDatabasePath`):
   * `Development`: `%LocalAppData%\PrathamNidhi\dev\prathamnidhi_dev.hdbx`
   * `Testing`: `%Temp%\prathamnidhi_test_<id>\prathamnidhi_test.hdbx` (auto-deleted)
   * `Staging` (Pre-Prod UAT): `%LocalAppData%\PrathamNidhi\staging\prathamnidhi_staging.hdbx`
   * `Production` (Real User): `%LocalAppData%\PrathamNidhi\prod\prathamnidhi.hdbx`

### 3. Daily Developer Commands (PowerShell)
```powershell
# 1. Build (must have 0 Warnings, 0 Errors)
dotnet build D:\ParthamNidhi\windows\PrathamNidhi.slnx --configuration Release

# 2. Run all Unit + Smoke + Input Validation Tests
dotnet test D:\ParthamNidhi\windows\PrathamNidhi.slnx --configuration Release --no-build

# 3. Security Vulnerability Check
dotnet list D:\ParthamNidhi\windows\PrathamNidhi.slnx package --vulnerable
```

### 4. How to Open & Inspect `prathamnidhi.hdbx`
1. Open **DB Browser (SQLCipher)** (bundled with DB Browser for SQLite).
2. Select your `.hdbx` file → choose **SQLCipher 4 defaults** → enter the encryption key → browse all 10 tables.

### 5. Git Workflow (`Branching.md` & `Message.md`)
* Work on a `feature/<kebab-case>` branch (never commit directly to `main`).
* Commit format: `[<MODULE>]-<feature|fix|refactor>: Message`
* Before merging to `main`: verify all tests pass, capture Desktop UI screenshot for `docs/user-manual/`, update `docs/qa/PrathamNidhi_QA_Tracker.csv` and `MODULE_STATUS.md`, and get user approval.

---

## PART B: HINGLISH DEVELOPER GUIDE (Aasaan Bhasha Mein)

### 1. Code Kahan Kya Rakha Hai?
* **`PrathamNidhi.Core`:** Sirf data models (`Bill`, `BillItem`, `Customer`) aur interfaces. Ismein koi database ya UI package nahi hai.
* **`PrathamNidhi.Application`:** Main kaam karne wale Use Cases (jaise `InitDatabaseUseCase`, `SaveBillUseCase`) aur galat input rokne wala validation.
* **`PrathamNidhi.Infrastructure`:** Asli SQLCipher `.hdbx` database code, 10 tables ka SQL, aur `Recovery_Key.txt` generator.
* **`PrathamNidhi.Desktop`:** `.NET 10` Blazor Hybrid (`HTML + CSS + Razor`, `PrathamDocs` Saffron theme `#FF6B00` ke saath — koi mushkil XAML nahi).
* **`database/`:** Is folder mein saare 10 tables aur queries alag `.sql` files mein hain taaki koi bhi aasaani se dekh sake.

### 2. Code Likhte Waqt Dhyan Rakhne Wale Rules
* **Chhoti Files & Methods:** Koi bhi file **150 lines** se badi na ho aur koi bhi method **15–20 lines** se bada na ho. Bada kaam ho toh chhota helper method banayein.
* **Galat Input Check:** Har naye feature ke saath negative test (`InputValidationTests`) zaroor likhein (jaise minus amount, galat date, ya khali naam).
* **`.NET 10` se `.NET 11` Upgrade:** Sirf `windows/Directory.Build.props` mein `net10.0` ko `net11.0` karna hoga—baaki code par koi effect nahi padega.
* **Har Feature ke Baad:**
  1. `dotnet build` (`0 Warnings`), `dotnet test` (100% Pass), aur `package --vulnerable` (`0`) run karein.
  2. Desktop app khol kar **Screenshot** lein aur `docs/user-manual/USER_MANUAL_EN_HI.md` update karein.
  3. `docs/qa/PrathamNidhi_QA_Tracker.csv` aur `MODULE_STATUS.md` update karke `feature/*` branch push karein, aur sab sahi hone par user permission se `main` par merge karein.
