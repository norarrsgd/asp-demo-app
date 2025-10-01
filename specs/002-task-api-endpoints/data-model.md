````markdown
# Data Model — Task API

## Entities

- Task
  - Id: GUID (inherited from `BaseEntity`)
  - Title: string (required, max 200)
  - Content: string (optional, max 5000)
  - Status: enum { New, InProgress, Done } (default: New)
  - CreatedAt: timestamp (inherited)
  - UpdatedAt: timestamp (inherited)
  - IsDeleted: bool (soft delete flag, default: false)
  - Version: int (optimistic concurrency token)

## Persistence
- Database: PostgreSQL
- Access: Dapper (Repository pattern) using `IDbConnection` (Npgsql)
- Table: tasks
  - Columns: id (uuid primary key), title (varchar(200)), content (text), status (varchar(20)), created_at (timestamp), updated_at (timestamp), is_deleted (boolean), version (int)

## Indexes & Constraints
- Primary key on id
- Index on status for filtering
- Index on is_deleted for quick exclusion
- Unique constraints: none required for title (titles may duplicate)

## Concurrency & Deletes
- Optimistic concurrency via `version` integer; UPDATE statements must include WHERE version = @expectedVersion and SET version = version + 1.
- Soft delete: set `is_deleted = true`; default list queries filter WHERE is_deleted = false.

````
