# Clean Architecture Coding Rules, Testing & Review

## Coding Guidelines

### DO

- **Meaningful Names**: Variable and function names must clearly express intent.
  ```python
  # Good
  user_email = get_user_email(user_id)

  # Bad
  x = get(id)
  ```
- **Small Functions**: Keep functions concise (ideally 20–30 lines max) with a single purpose.
- **DRY Principle**: Extract shared logic into reusable helpers instead of duplicating code.
- **Error Handling**: Handle expected failure modes explicitly; never swallow exceptions silently.
- **Meaningful Comments**: Explain *why* a non-obvious decision was made, not *what* the code does.
- **Environment Variables**: Store secrets and configuration in environment variables, never in source code.

### DON'T

- Create God Classes or God Functions that handle everything in one place.
- Use magic numbers (`if status == 3` → use named constants/enums like `if status == OrderStatus.Pending`).
- Write deeply nested blocks (avoid >3 levels of nesting; use early returns).
- Abuse global mutable state.
- Concatenate raw user input into SQL queries.

## Testing Strategy

| Test Type | Coverage Goal | Recommended Tools |
|-----------|--------------|-------------------|
| **Unit Tests** | 80%+ on Domain & Application | xUnit / NUnit / Jest / PyTest |
| **Integration Tests** | Critical API & DB flows | WebApplicationFactory / Supertest |
| **E2E Tests** | Core user journeys | Playwright / Cypress |
| **Security Tests** | All public endpoints | OWASP ZAP |

## Code Review Checklist

- [ ] Is the code readable, modular, and following Clean Architecture boundaries?
- [ ] Are secrets, tokens, or sensitive user data protected from exposure?
- [ ] Are edge cases and error paths handled properly?
- [ ] Are unit/integration tests included for new logic?
- [ ] Are there any N+1 queries or obvious performance bottlenecks?
- [ ] Is logging structured and free of sensitive PII/credentials?

---
Next: [Ethical Code of Conduct](../security/EthicalCode.md)
