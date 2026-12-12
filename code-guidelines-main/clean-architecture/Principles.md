# Clean Architecture Principles

Use these core principles for every project without exception.

## SOLID Principles

| Principle | Rule |
|-----------|------|
| **Single Responsibility (SRP)** | Every class or function should have only ONE responsibility / reason to change. |
| **Open/Closed (OCP)** | Open for extension, closed for modification. Use abstractions and interfaces. |
| **Liskov Substitution (LSP)** | Subtypes must be substitutable for their base types without breaking behavior. |
| **Interface Segregation (ISP)** | Prefer small, focused interfaces over large, general-purpose ones. |
| **Dependency Inversion (DIP)** | High-level business modules must not depend on low-level implementation details; both should depend on abstractions. |

## Dependency Rule

- Dependencies always point **inward** toward the Domain layer.
- **Domain** has zero dependencies on frameworks, databases, or UI.
- **Application** depends only on Domain.
- **Infrastructure** & **Presentation** depend on Application/Domain interfaces, never the reverse.

---
Next: [Project Structure](./ProjectStructure.md)
