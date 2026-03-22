# Library Book Tracking API

HTTP API for tracking library books, members, and checkouts.

## Scope

This project implements the core assessment requirements:

1. List all books and indicate availability
2. List books checked out by a member
3. Check out a book

It also includes:
- SQL Server persistence with EF Core migrations
- Runtime database seeding
- Swagger/OpenAPI
- Docker Compose setup
- Unit + integration tests

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- MediatR + FluentValidation
- Serilog
- Clean Architecture
- xUnit + FluentAssertions + NSubstitute
- Bogus (fake data generation)

## Domain Model

- **Book**: stores book information (ISBN, title, author, year)
- **BookCopy**: a physical copy of a book (like copy 001, 002, etc.)
- **Member**: a person who borrows books
- **Checkout**: when someone borrows a book

### How It Works

- You can only borrow a book if we have a copy available.
- A book is available if no one has borrowed it yet, or it has been returned.
- The `/api/books` endpoint shows how many copies are available. It does **not** show who currently has the book.

## API Endpoints

### 1) List all books

`GET /api/books?PageNumber=1&PageSize=10&ISBN=&Title=`

Example response:

```json
{
  "id": 1,
  "isbn": "9780132350884",
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "publicationYear": 2008,
  "isAvailable": true,
  "availableBooks": 3
}
```

### 2) Get books borrowed by a member

`GET /api/members/{memberId}/checked-out-books`

Shows all books that a member currently has.

### 3) Borrow a book

`POST /api/checkouts`

Request:

```json
{
  "isbn": "9780132350884",
  "memberId": "a0000000-0000-0000-0000-000000000001"
}
```

## Run with Docker (recommended)

From repository root:

```bash
docker compose up -d --build
```

Swagger:
- `http://localhost:8081/` (redirects to Swagger)
- `http://localhost:8081/swagger`

### Environment Variables

Set in `.env`:

- `DB_USER`
- `DB_PASSWORD`
- `DB_NAME`

`docker-compose.yml` injects these into SQL Server + API connection string.

## Run Locally (without Docker)

### Prerequisites

- .NET 8 SDK or later
- SQL Server (local instance or remote)
- Connection string configured in `appsettings.json`

### Steps

```bash
dotnet restore
dotnet run --project src/WebAPI
```

## Tests

Run all tests:

```bash
dotnet test
```

Current test projects:
- `tests/UnitTests`
- `tests/IntegrationTests`

## How It Works

- The database is automatically set up when the app starts.
- Sample data is loaded from: `src/Infrastructure/Persistence/Data/Seed/ApplicationDbContextSeed.cs`
- The API documentation (Swagger) can be turned on or off in the settings.

## Future Improvements

- **Authentication**: Add JWT-based authentication with refresh token flow.
- **Authorization**: Add role/permission policies (for example: Librarian/Admin-only checkout management actions).
- **Caching**: Add caching for read-heavy endpoints like `/api/books` and `/api/members` queries.
- **Rate Limiting**: Add per-IP and per-user request throttling to protect public endpoints.
- **API Versioning**: Introduce versioned routes and Swagger docs (e.g. `/api/v1/...`, `/api/v2/...`).
- **Observability**: Add OpenTelemetry tracing + metrics + centralized log aggregation.
- **Resilience**: Add Polly retry/circuit-breaker policies for external dependencies and transient DB/network failures.
- **Security Hardening**: Add strict CORS policy, security headers, request size limits, and input sanitization.
- **Background Jobs**: Add scheduled jobs for overdue reminder notifications and housekeeping tasks.
- **CI/CD & Quality Gates**: Add pipeline checks for tests, formatting, static analysis, and vulnerability scanning.
- **Expanded Test Coverage**: Add endpoint-level contract tests and more edge-case integration tests.
- **Testcontainers for SQL Server**: Run integration tests Test with actual SQL Server databases instead of fake ones.
- **End-to-End API Tests**: Add full workflow E2E tests a real running API environment.



