# DemoApp Constitution

<!--
Sync Impact Report
- Version change: 1.1.0 -> 1.2.0
- Modified principles/sections: 
  - I. Explicit Types & Readability (enhanced with modern C# features)
  - Additional Constraints (expanded framework and dependency requirements)
- Added guidance: 
  - Modern C# features (primary constructors, records, collection expressions, etc.)
  - Enhanced .NET 9 and C# 12 requirements
  - Specific dependency management guidelines
  - Dapper ORM with PostgreSQL specifications
- Templates requiring updates:
	- .specify/templates/plan-template.md ✅ aligned (Constitution Check explicit)
	- .specify/templates/spec-template.md ✅ aligned (mandatory sections reminder)
	- .specify/templates/tasks-template.md ✅ aligned (TDD requirements)
- Follow-up TODOs:
	- RATIFICATION_DATE intentionally deferred (TODO(RATIFICATION_DATE)).
-->

## Core Principles

### I. Explicit Types & Readability (NON-NEGOTIABLE)
All code MUST favor explicit, descriptive types and identifiers. Use modern C# 12 features
when they increase clarity, but prefer explicit type declarations for public surface
areas and for any variable whose type is not obvious at a glance. Public APIs, DTOs,
and method signatures MUST be fully typed and documented.

**Required Modern C# Features:**
- **Primary constructors** MUST be used for dependency injection in services and repositories
- **Record types** MUST be used for DTOs, configuration models, and immutable data structures
- **Collection expressions** (`[]`) MUST be used for list initialization
- **Target-typed new** (`new()`) SHOULD be used when type context is clear
- **Switch expressions** MUST be used instead of switch statements for pattern matching
- **Expression bodies** SHOULD be used for single-line methods and properties
- **Nullable reference types** MUST be enabled project-wide (`<Nullable>enable</Nullable>`)

Rationale: explicit types improve readability, tooling support, and long-term maintainability.
Modern C# features reduce boilerplate while maintaining type safety and readability.

Tests (unit, integration, contract) MUST assert concrete types and shapes where applicable.

### II. Feature-First Structure (Feature Folders)
Code MUST be organized by feature (feature folders). Each feature folder SHOULD contain
its models, services, endpoints, and tests when practical. This reduces cross-file
navigation and groups implementation with its tests and documentation. 

**Required Structure:**
- Features in `/features/[feature-name]/` folders
- Each feature MUST have: `Program.cs`, `GlobalUsings.cs`, `appsettings.json`
- Services in `Services/` subfolder with interfaces in `Services/Interface/`
- Endpoints in `Endpoints/` subfolder using minimal APIs
- Feature-specific models in `Models/` subfolder

New features MUST include a brief quickstart or README inside the feature folder describing how to
exercise the feature locally.

### III. Observability & Structured Logging (SHOULD)
Services SHOULD emit structured logs (JSON or equivalent) for key events and errors.
Correlation IDs or trace context SHOULD be propagated across request boundaries. Core
flows (authentication, main API calls) SHOULD expose simple metrics (counts, errors,
latencies). Sensitive data MUST NOT be emitted to logs.

## Additional Constraints: Security & Tooling

### Framework Requirements
- **Framework**: ASP.NET Core 9.0 with minimal APIs (modern C# 12)
- **Target Framework**: `net9.0` for all projects
- **Language Version**: C# 12 with modern features enabled
- **Nullable Reference Types**: MUST be enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: MUST be enabled (`<ImplicitUsings>enable</ImplicitUsings>`)
- **Warnings as Errors**: MUST be enabled (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`)

Use explicit types for endpoints and DTOs. All public APIs MUST use explicit typing.

### Data Access Requirements
- **Primary database**: PostgreSQL is the preferred primary database for the project
- **ORM**: Dapper MUST be used for lightweight, performant data access
- **Connection Management**: Scoped `IDbConnection` instances with Npgsql provider
- **Repository Pattern**: MUST be implemented with interface-based design
- Use managed providers (e.g., Azure Database for PostgreSQL) when possible for production
- Local development may use a local Postgres instance or a container
- Use a migrations-based approach (EF Core Migrations, FluentMigrator, or equivalent) for schema changes

Rationale: PostgreSQL offers robust SQL features, extension ecosystem, and strong .NET ecosystem support.
Dapper provides performance with minimal overhead while maintaining SQL control.

### Authentication & Security
- **JWT Authentication**: MUST use `Microsoft.AspNetCore.Authentication.JwtBearer`
- **Token Management**: Support multiple grant types (client_credentials, password, refresh_token)
- **Configuration**: Use strongly-typed configuration with Options pattern
- **Secrets**: Store outside source control (env vars, Azure Key Vault). Do not check secrets into repo
- **Rate Limiting**: MUST implement per-IP rate limiting for user-facing APIs

### Code Quality & Analysis
- **Static Analysis**: Enable Roslyn analyzers and EditorConfig. CI MUST run analyzers and formatting checks
- **Global Usings**: Organize by category (System, Microsoft, Project namespaces)
- **Naming Conventions**: PascalCase for public members, _PascalCase for private methods
- **Error Handling**: Use `ServiceResponse<T>` pattern for standardized API responses
- **Async Operations**: All I/O operations MUST use async/await patterns

## Development Workflow & Quality Gates
- PRs are REQUIRED for changes to `main`. Each PR MUST include:
	- A short description of the change and rationale
	- Associated tests (contract/integration/unit) or a justification for omission
	- Versioning notes if public API is modified
- At least one approving review is required for most PRs. Changes to cross-cutting
	principles (types, testing, observability, versioning) require two approvers.
- CI MUST run: build, static analysis, unit tests, contract tests, integration smoke tests.
- Merge is blocked until CI green. Exceptions require documented justification and two
	approvers.

## Governance
This constitution is the canonical guidance for engineering decisions in this repository.

- Proposing amendments: Create a PR against `.specify/memory/constitution.md` that
	describes the change, rationale, and migration plan (if applicable).
- Approval rules:
	- PATCH-level changes (typo, small clarifications): 1 approver
	- MINOR-level changes (add a non-negotiable principle or materially expand guidance):
		2 approvers
	- MAJOR-level changes (redefine or remove a non-negotiable principle): stakeholder
		sign-off and documented migration plan; consider wider review
- Versioning of this document follows semantic versioning (see Version line below).
- Compliance reviews SHOULD run quarterly; CI checks that encode constitutional rules
	MUST be fixed before merging dependent work.

**Version**: 1.2.0 | **Ratified**: TODO(RATIFICATION_DATE): "Original adoption date unknown" | **Last Amended**: 2025-10-01

<!-- Deferred items
- TODO(RATIFICATION_DATE): Ask stakeholders to provide original ratification date or
	accept proposed ratification date when merging this PR.
-->