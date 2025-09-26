# DemoApp Constitution

<!--
Sync Impact Report
- Version change: 1.0.0 -> 1.1.0
- Modified principles/sections: Additional Constraints updated to specify PostgreSQL
- Added guidance: Primary DB = PostgreSQL; migrations-based schema management
- Templates requiring updates:
	- .specify/templates/plan-template.md ✅ updated (Constitution Check explicit)
	- .specify/templates/spec-template.md ✅ updated (mandatory sections reminder)
	- .specify/templates/tasks-template.md ⚠ pending (already aligned with TDD)
- Follow-up TODOs:
	- RATIFICATION_DATE intentionally deferred (TODO(RATIFICATION_DATE)).
-->

## Core Principles

### I. Explicit Types & Readability (NON-NEGOTIABLE)
All code MUST favor explicit, descriptive types and identifiers. Use modern C# features
when they increase clarity, but prefer explicit type declarations for public surface
areas and for any variable whose type is not obvious at a glance. Public APIs, DTOs,
and method signatures MUST be fully typed and documented. Rationale: explicit types
improve readability, tooling support, and long-term maintainability.

Tests (unit, integration, contract) MUST assert concrete types and shapes where
applicable.

### II. Feature-First Structure (Feature Folders)
Code MUST be organized by feature (feature folders). Each feature folder SHOULD contain
its models, services, endpoints, and tests when practical. This reduces cross-file
navigation and groups implementation with its tests and documentation. New features
MUST include a brief quickstart or README inside the feature folder describing how to
exercise the feature locally.

### III. Observability & Structured Logging (SHOULD)
Services SHOULD emit structured logs (JSON or equivalent) for key events and errors.
Correlation IDs or trace context SHOULD be propagated across request boundaries. Core
flows (authentication, main API calls) SHOULD expose simple metrics (counts, errors,
latencies). Sensitive data MUST NOT be emitted to logs.

## Additional Constraints: Security & Tooling
- Framework: ASP.NET minimal APIs (modern C#). Use explicit types for endpoints and DTOs.
- Static analysis: Enable Roslyn analyzers and EditorConfig. CI MUST run analyzers and
	formatting checks.
- Secrets: Store outside source control (env vars, Azure Key Vault). Do not check secrets
	into repo.

- Primary database: PostgreSQL is the preferred primary database for the project.
	- Use managed providers (e.g., Azure Database for PostgreSQL) when possible for
		production. Local development may use a local Postgres instance or a container.
	- Use a migrations-based approach (EF Core Migrations, FluentMigrator, or equivalent)
		for schema changes. Rationale: PostgreSQL offers robust SQL features, extension
		ecosystem, and strong .NET ecosystem support.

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

**Version**: 1.1.0 | **Ratified**: TODO(RATIFICATION_DATE): "Original adoption date unknown" | **Last Amended**: 2025-09-26

<!-- Deferred items
- TODO(RATIFICATION_DATE): Ask stakeholders to provide original ratification date or
	accept proposed ratification date when merging this PR.
-->