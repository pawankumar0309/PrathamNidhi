# Security Tools Arsenal & OWASP Mapping

## Common Vulnerabilities & Tools

| Vulnerability | Primary Tools | OWASP Top 10 |
|--------------|---------------|--------------|
| **SQL Injection** | sqlmap, Burp Suite | A03 (Injection) |
| **Cross-Site Scripting (XSS)** | XSSer, Burp Suite | A03 (Injection) |
| **Broken Authentication** | Burp Suite, Hydra | A07 (Auth Failures) |
| **IDOR / Broken Access Control** | Manual + Burp Repeater/Autorize | A01 (Broken Access Control) |
| **SSRF** | Burp Collaborator, Manual | A10 (SSRF) |
| **XXE** | XXEinjector, Burp Suite | A05 (Security Misconfig) |
| **Command Injection** | Manual, Commix | A03 (Injection) |
| **Insecure File Upload** | Manual, Burp Suite | A08 (Integrity Failures) |

## Categorized Tool Arsenal

```text
RECONNAISSANCE
├── Nmap            — Port & service scanner
├── theHarvester    — Email & subdomain OSINT
├── Shodan          — Internet-connected device search
├── Maltego         — Visual OSINT & link analysis
└── Recon-ng        — Automated recon framework

SCANNING & EXPLOITATION
├── Metasploit      — Exploitation framework
├── Burp Suite      — Web application security testing proxy
├── Nikto           — Web server scanner
├── OWASP ZAP       — Automated DAST web scanner
└── sqlmap          — SQL injection detection & verification

PASSWORD & AUTH TESTING
├── Hydra           — Network login testing
├── Hashcat         — GPU password hash auditing
├── John the Ripper — Password hash auditing
└── CeWL            — Custom wordlist generator

NETWORK & WIRELESS
├── Aircrack-ng     — Wi-Fi security auditing
├── Wireshark       — Network packet analyzer
└── Kismet          — Wireless network detector

DEFENSE & MONITORING
├── Splunk          — SIEM & log analysis
├── Snort           — Intrusion detection (IDS)
└── OpenVAS         — Vulnerability scanner
```

---
Next: [Secure Coding Checklist](./SecureCoding.md)
