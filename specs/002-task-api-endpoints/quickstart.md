````markdown
# Quickstart — Task API

Prereqs: .NET 9 SDK, running Postgres, and the Auth API for obtaining JWT tokens.

1. Start Postgres (locally or via Docker).
2. Ensure connection string in `features/task/appsettings.json` (create if missing) points to local Postgres.
3. Run the API:

```bash
cd features/task
dotnet run
```

4. Obtain JWT token from Auth API (client credentials or user/password) and set Authorization header:

Authorization: Bearer <token>

5. Create a task:
Note: Apply manual SQL migration scripts before running the API (see `migrations/` folder if present).

POST /api/tasks
{
  "title": "Buy milk",
  "content": "2 liters",
  "status": "New"
}

6. List tasks:

GET /api/tasks

7. Update a task (full replace):

PUT /api/tasks/{id}
{
  "title": "Buy milk and eggs"
}

8. Delete a task:

DELETE /api/tasks/{id}

````
