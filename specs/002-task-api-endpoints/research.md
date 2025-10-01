````markdown
# Phase 0 — Research: Task API Endpoints

## Decision log

1. Authorization
   - Decision: Authenticated global — endpoints require JWT auth and any authenticated user may create/update/delete tasks.
   - Rationale: User selected "Authenticated (global)" during clarification. This aligns with project's constitution requiring JWT authentication.
   - Alternatives considered: Owner-scoped ownership model (rejected due to user's choice and lower scope).

2. Pagination & Filtering (open)
   - Status: Partial — not specified by the user.
   - Recommendation: Implement basic paging (page, pageSize) and optional filter by Status; this keeps the API practical and implements common needs while avoiding over-design.
   - Research tasks: determine default pageSize (recommend 20) and maximum pageSize (recommend 100).

3. Delete semantics (open)
   - Status: Partial — not specified.
   - Recommendation: Implement soft delete (IsDeleted flag) by default to avoid accidental data loss. Provide hard-delete administrative operation later if required.

4. Concurrency (open)
   - Status: Partial — not specified.
   - Recommendation: Implement optimistic concurrency using an integer Version column or UpdatedAt timestamp check. Prefer a Version (int) for deterministic conflict detection.

5. Field constraints (open)
   - Status: Partial — not specified.
   - Recommendation: Title max length = 200 chars, Content max length = 5000 chars. Title must be non-empty.

6. Non-functional targets (open)
   - Status: Missing.
   - Recommendation: Baseline goals: p95 latency <200ms for simple CRUD ops on a single app instance; support up to 1000 concurrent users. These are placeholders — adjust after load tests.

## Outputs (to be used by Phase 1)
- Agree on pagination defaults: page=1, pageSize=20, maxPageSize=100
- Use soft-delete semantics with `IsDeleted` boolean column and filter by default in queries
- Add `Version` (int) column for optimistic concurrency
- Apply field constraints: Title <=200, Content <=5000
- JWT authentication required (use existing Auth feature and shared `common` JWT settings)

````
