# Error-Free Build, Git Commit & Change Tracking Rules

> **Mandatory Rule:** No code or documentation change may be committed or pushed to Git if there are any build, type, lint, or test errors.

---

## 1. Pre-Commit & Pre-Push Gate (Error-Free Only)

Before running `git commit` or `git push`, ALL of the following checks must pass with **0 errors**:

1. **Type Check:** `tsc --noEmit` (0 errors)
2. **Lint / Clean Up:** `npm run lint` (0 errors, 0 unresolved warnings)
3. **Production Build:** `npm run build` (must succeed cleanly)
4. **Automated Tests:** `npm test` (100% passing)

> **Rule:** Agar build ya test mein ek bhi error hai, toh pehle error fix karo — usse pehle Git mein commit ya push **nahi** karna hai.

---

## 2. Simple & Easy-to-Understand Git Commit Messages

Follow the format from [Message.md](./Message.md), using **simple, plain English** so anyone can immediately understand what changed:

```text
[<MODULE_NAME>]-<feature|fix|refactor|cleanup|docs>: Simple clear message
```

### Examples
```text
[PdfSplitMerge]-feature: Added PDF merge and page range split support.
[PdfSplitMerge]-fix: Fixed crash when uploading empty or corrupt PDF file.
[Security]-feature: Added RAM wipe button to clear files from browser memory.
[Docs]-docs: Added Scope, BRD, SRS, HLD, LLD, and RTM documents.
```

---

## 3. Branching Rules (Aligned with [Branching.md](./Branching.md))

- `main` — Production-ready, 100% error-free code only.
- `qa` / `uat` — Testing & acceptance branches.
- `feature/<kebab-case>` — New features (e.g., `feature/pdf-split-merge`).
- `bugfix/<kebab-case>` — Bug fixes (e.g., `bugfix/pdf-corrupt-file-crash`).
- `hotfix/<kebab-case>` — Urgent production fixes from `main`.

---

## 4. Mandatory `.md` Change Log & Change Request Tracking

Every change in the project must be recorded in Markdown:
1. **`docs/ChangeLog.md`** — Log every completed change (Date, Module, Summary, Build Status, Commit Reference).
2. **`docs/ChangeRequests.md`** — Log every new Change Request (`CR-001`, `CR-002`, ...) with Reason, Impacted Modules, Approval Status, and Completion Date.

---
Back to: [Repository Home](../README.md)
