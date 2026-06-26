# SecureFileService

SecureFileService is a .NET 9 Web API for secure user authentication and protected file storage.

## Project Scope
This implementation demonstrates:
- Secure authentication basics (registration, login, JWT issuance)
- Protected file upload/download endpoints
- Ownership-based access control for file retrieval
- Basic secure input handling for credentials and files

It does not yet implement full RBAC or password-manager vault capabilities.

## Tech Stack
- ASP.NET Core Web API (.NET 9)
- Entity Framework Core
- SQLite
- BCrypt for password hashing
- JWT Bearer Authentication
- Swagger/OpenAPI

## Repository Structure
- `Program.cs` : startup, dependency injection, middleware, JWT validation, CORS, Swagger
- `Controllers/AuthController.cs` : register/login endpoints and password policy enforcement
- `Controllers/FileController.cs` : secure upload/download endpoints and owner checks
- `Data/AppDbContext.cs` : EF Core context and DB constraints
- `Models/` : entity and request models
- `Storage/uploads/` : uploaded file payloads
- `docs/ARCHITECTURE.md` : architecture diagram + trust boundaries
- `docs/THREAT_MODEL.md` : threat analysis
- `docs/MITIGATION_MAPPING.md` : threat -> mitigation mapping
- `docs/DEMO_PRESENTATION_PLAN.md` : 10-minute presentation and demo script

## Secure Implementation Evidence

### 1) Secure Handling of Untrusted Input
- Request model validation for register/login payloads.
- Password complexity checks on registration.
- Upload validation in file endpoint:
  - Max size 2 MB
  - Extension allow-list (`.pdf`, `.png`, `.jpg`, `.txt`)
  - Empty file checks
- File names are randomized using GUID storage names to reduce path/filename abuse.

### 2) Authentication and Authorization
- JWT tokens issued on successful login.
- JWT validation configured for issuer, audience, and signing key.
- `[Authorize]` protects upload/download endpoints.
- Download endpoint enforces ownership (`fileRecord.UserId == currentUserId`).

### 3) Secure Error Handling and Defaults
- Most failures return explicit but controlled status codes (`400`, `401`, `403`, `404`, `409`).
- Startup fails fast if JWT key is missing/weak (<32 chars).
- DB schema enforces unique username and email.

Note: one login catch block currently returns internal exception detail; production build should log details server-side and return generic error text.

### 4) Code Quality and Readability
- Clear separation of concerns (startup/controllers/data/models).
- Strongly typed request/response patterns.
- Consistent async I/O for DB and file operations.

## How to Run
1. Ensure .NET 9 SDK is installed.
2. From project root, run:

```bash
dotnet restore
dotnet run
```

3. Open Swagger UI (typically `https://localhost:<port>/swagger`) and test endpoints.

## API Summary
- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/files/upload` (Bearer token required)
- `GET /api/files/download/{fileId}` (Bearer token required)

## Security Design Decisions Highlighted
1. Passwords are hashed with BCrypt (never stored plaintext).
2. Access to files is protected by both authentication and ownership authorization.
3. JWT validation enforces signature + issuer + audience, not just token presence.

## Known Gaps and Planned Hardening
- Add API rate limiting and login lockout controls.
- Restrict CORS origins in production.
- Remove internal exception details from API responses.
- Add content-signature validation and optional malware scanning.
- Move JWT key out of `appsettings.json` into secret management.
- Optionally encrypt files at rest.
