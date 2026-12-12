# Penetration Test Report Template

Use this standardized template to document authorized security assessments.

```markdown
# Penetration Test Report

## 1. Executive Summary
- **Client / Project:** [Project Name]
- **Scope:** [Target domains, IPs, APIs]
- **Testing Period:** [Start Date – End Date]
- **Overall Risk Rating:** Critical / High / Medium / Low

## 2. Findings Summary

| ID | Vulnerability | Severity | CVSS Score | Status |
|----|--------------|----------|-----------|--------|
| FINDING-01 | SQL Injection | Critical | 9.8 | Open |
| FINDING-02 | Broken Authentication | High | 7.5 | Open |

## 3. Detailed Findings

### FINDING-01: [Vulnerability Title]
- **Location:** `/api/users?id=`
- **Severity:** Critical (CVSS 9.8)
- **Description:** Clear explanation of the vulnerability and root cause.
- **Proof of Concept:** Step-by-step reproduction steps / sanitized request-response.
- **Impact:** Business and technical impact if exploited.
- **Remediation:** Actionable fix (e.g., use parameterized queries).

## 4. Prioritized Recommendations
1. **Immediate (Critical):** ...
2. **Short-term (High):** ...
3. **Long-term (Medium/Low):** ...
```

---
Next: [Security Learning Roadmap](./LearningRoadmap.md)
