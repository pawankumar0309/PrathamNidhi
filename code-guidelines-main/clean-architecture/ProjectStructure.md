# Clean Architecture Project Structure

Organize projects into four distinct layers so business rules stay isolated from frameworks, databases, and UI.

## Standard Folder Structure

```text
project-root/
│
├── src/
│   ├── domain/           # Business Entities & Rules (no external framework dependencies)
│   │   ├── entities/
│   │   ├── value-objects/
│   │   └── interfaces/
│   │
│   ├── application/      # Use Cases / Business Logic
│   │   ├── use-cases/
│   │   ├── services/
│   │   └── dtos/
│   │
│   ├── infrastructure/   # Database, APIs, External Services
│   │   ├── database/
│   │   ├── repositories/
│   │   └── external-apis/
│   │
│   └── presentation/     # UI / Controllers / Routes
│       ├── controllers/
│       ├── routes/
│       └── middlewares/
│
├── tests/
│   ├── unit/
│   ├── integration/
│   └── e2e/
│
├── docs/
└── config/
```

## Layer Responsibilities

1. **Domain**: Core enterprise entities, value objects, domain events, and repository/service interfaces.
2. **Application**: Application-specific business rules, use cases, DTOs, and orchestration.
3. **Infrastructure**: Concrete implementations of repositories, ORM/EF Core, email/SMS providers, and third-party APIs.
4. **Presentation**: Controllers, API endpoints, middlewares, request validation, and UI views.

---
Next: [Coding Rules & Checklist](./CodingRules.md)
