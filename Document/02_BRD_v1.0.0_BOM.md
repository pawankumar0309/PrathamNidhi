# 02_BRD_v1.0.0_BOM.md
**Product Name:** `PrathamNidhi` (प्रथम निधि)  
**Document ID:** `PrathamNidhi-DOC-02-BOM`  
**Version:** `v1.0.0`  
**Effective Date:** 27-Nov-2026  
**Compatibility Type:** Hardware / Software / Printer Compatibility BOM  
**Derived From:** `01_Project_Scope_v1.0.0.md` (Step 1 — APPROVED/LOCKED)  
**Language:** Bilingual (`-EN` + `-HI`)

---

## 1. Hardware Specification

### Android Devices (Minimum Specs)
- **Microphone**: Required for voice AI entry
- **Bluetooth**: Required for drive-by sync (Bluetooth/Wi-Fi Direct) and staff device pairing
- **Camera**: Optional for scanner integration (not required for v1.0 voice-only)
- **Operating System**: Android 8.0+ with Device Admin support for Staff kiosk mode

### Windows PCs/Laptops
- **Minimum RAM**: 4GB
- **Minimum Storage**: 100GB available space for `.hdbx` vault
- **.exe App**: PrathamNidhi Windows desktop application
- **USB Ports**: For USB-OTG adapter and pen-drive backup/restore
- **Network**: Wi-Fi adapter for hotspot/direct connectivity

### Thermal Receipt Printers
- **Width Support**: 58mm or 80mm thermal paper
- **Protocol**: ESC/POS command set compatibility
- **Connection**: USB or Bluetooth connection to the host device

### A4-Capable Printers
- **Type**: Laser or inkjet printer
- **Function**: A4 PDF invoice and ledger report printing
- **Connection**: USB or network connectivity

### Connectivity Adapters
- **USB OTG Adapter**: For connecting USB devices (printers, pen-drives) to Android mobile
- **Bluetooth Dongle**: For Bluetooth connectivity when built-in Bluetooth is insufficient
- **Wi-Fi Dongle**: For additional Wi-Fi connectivity options

---

## 2. Software Specification

### PrathamNidhi v1.0.0 Android App
- **Platform**: Android Owner Mode + Staff Mode (kiosk via Device Admin)
- **Features**: Voice AI entry, offline billing, `.hdbx` vault management, Bluetooth/Wi-Fi Direct sync, E2EE P2P Tunnel
- **Recovery**: Auto-downloaded `Recovery_Key.txt` to Android Downloads folder on vault initialization

### PrathamNidhi v1.0.0 Windows .exe App
- **Platform**: Windows Desktop App
- **Features**: Full financial reports, backup management, PDF/print generation, SYSTEM-level ACL protection, paired sync with Android Owner Mode
- **Security**: Hardware-bound `.hdbx` vault with transparent data encryption (TDE), anti-ransomware ACL lock
- **Recovery**: Auto-downloaded `Recovery_Key.txt` to Windows Desktop/Documents on vault initialization

### `.hdbx` Vault Format Specification
- **Encryption**: Hardware-bound encrypted vault with Transparent Data Encryption (TDE)
- **Structure**: 10-table schema (Users, Devices, Customers with UdhaarBalance, Suppliers, Items, RateHistory, Transactions, TransactionItems, AuditLogs, SyncQueue)
- **Protection**: Anti-ransomware extension-lock shield, black-box packaging, no exposed `.mdf`/`.db` files
- **Backup**: Encrypted USB/Pen-Drive export/import capability

### Local IPC Driver
- **Windows**: Named Pipes for device-to-device communication
- **Android**: Binder/LocalSocket for device-to-device communication
- **Zero open localhost HTTP ports**: No network attack surfaces

### E2EE P2P Sync Engine
- **Protocol**: WebRTC / Tailscale-style encrypted mesh
- **Encryption**: End-to-End encryption (X25519 + AES-GCM), Zero-Knowledge Transit
- **Operation**: Peer-to-peer only; zero data touches cloud servers
- **Use Cases**: Outside-shop sync between shop device and Owner's mobile over mobile data/Wi-Fi

### Recovery_Key.txt Generator
- **Format**: 24-word recovery phrase/key
- **Generation**: Immediate at `.hdbx` vault initialization
- **Storage Location**: 
  - Android Owner Mode: Default Downloads folder
  - Windows PC: Desktop/Documents folder
- **Security**: Clear prompt advises Owner to move file to secure USB/Pen-Drive immediately
- **Platform Agnostic**: Generated regardless of initialization platform (Android or Windows)

---

## 3. Printer Compatibility

### Thermal Receipt Printers (58mm/80mm)
- **Supported Models**: Standard ESC/POS thermal receipt printers
- **Width**: 58mm (compact) or 80mm (standard)
- **Connection**: USB or Bluetooth to host device
- **Commands**: ESC/POS command set for receipt generation
- **Usage**: Fast counter bills and sales slips

### A4 Laser/Inkjet Printers
- **Supported Models**: Standard A4 printers
- **Function**: Wholesale/mandi invoices and ledger reports
- **Output**: PDF invoices printed on A4 paper
- **Connection**: USB or network connectivity

### Supported Models/Driver List
- **Thermal Printer Models**: [List of verified ESC/POS compatible models]
- **A4 Printer Models**: [List of verified A4 compatible models]
- **Driver Requirements**: Native ESC/POS support for thermal, native GDI or PCL for A4
- **Compatibility**: Zero third-party SDKs required

---

## 4. Compliance & Certification

### Zero Third-Party SDKs
- All software components are native or use first-party SDKs only
- No external dependencies for core functionality

### 100% Offline-First Certification
- Core functions operate without internet connectivity
- Sync is opportunistic and background-dependent
- No feature requires real-time server availability

### Bilingual (EN/HI) Compliance
- All technical documentation available in English and Hindi
- Parallel content verification required (QA checklist AUD-04)

### Data Sovereignty
- All data resides in local `.hdbx` vault
- Zero external data leakage
- Owner is sole cryptographic key-holder

---

## 5. Change Log

| Change ID | Description | Date |
|-----------|-------------|------|
| CHG-014 | BOM repurposed to Hardware/Software/Printer Compatibility BOM (Option B) | 27-Nov-2026 |
| CHG-015 | Change Register update for BOM change | 27-Nov-2026 |

---