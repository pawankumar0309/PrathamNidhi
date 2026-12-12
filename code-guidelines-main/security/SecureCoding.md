# Secure Coding Checklist & SDLC Workflow

## Developer Secure Coding Checklist

- [ ] **Input Validation**: Validate, type-check, and sanitize all user-supplied inputs on the server side.
- [ ] **Parameterized Queries**: Always use parameterized queries or ORM bindings; never concatenate raw SQL.
- [ ] **Authentication**: Enforce strong password policies, salted hashing (Argon2/bcrypt), and MFA where applicable.
- [ ] **Authorization**: Enforce server-side access control on every endpoint and resource (prevent IDOR).
- [ ] **HTTPS Everywhere**: Enforce TLS/HTTPS and redirect all plain HTTP traffic.
- [ ] **Security Headers**: Configure `Content-Security-Policy`, `Strict-Transport-Security`, `X-Content-Type-Options`, and `X-Frame-Options`.
- [ ] **Secret Management**: Never commit `.env` files, API keys, or connection strings to Git.
- [ ] **Dependency Hygiene**: Regularly audit and update third-party packages (`dotnet list package --vulnerable`, `npm audit`).
- [ ] **Safe Error Handling**: Never expose stack traces, SQL errors, or internal paths in production responses.
- [ ] **Rate Limiting**: Apply rate limiting and account lockout on login, OTP, and sensitive endpoints.
- [ ] **Logging & Monitoring**: Log authentication events, access denials, and anomalies without logging secrets/PII.
- [ ] **Encryption**: Encrypt sensitive data both in transit (TLS 1.2+) and at rest.

## Combined Clean Architecture + Security SDLC

```mermaid
flowchart TD
    A["Requirements"] --> B["Clean Architecture Design"]
    B --> C["Secure Coding Practices"]
    C --> D["Unit & Integration Tests"]
    D --> E["Security Testing / Pentest"]
    E --> F{"Vulnerabilities Found?"}
    F -->|Yes| C
    F -->|No| G["Documentation & Report"]
    G --> H["Deployment"]
    H --> I["Monitoring & Logging"]
```

---
Next: [Penetration Test Reporting Template](./ReportingTemplate.md)
