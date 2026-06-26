# System Overview and Architecture

## 1) System Purpose and Functionality
SecureFileService is an ASP.NET Core Web API that provides:
- User registration and login
- JWT-based authentication
- Authenticated file upload and download
- Per-user file ownership enforcement

Main workflow:
1. User registers (`POST /api/auth/register`).
2. User logs in (`POST /api/auth/login`) and receives a JWT.
3. User uploads a file (`POST /api/files/upload`) with Bearer token.
4. User downloads own file (`GET /api/files/download/{fileId}`) with Bearer token.

## 2) Key Assets
- User credentials (password hashes, not plaintext)
- JWT signing key (`Jwt:Key`)
- Authentication tokens (JWTs)
- Uploaded file contents in `Storage/uploads/`
- File metadata in SQLite database (`securefileservice.db`)
- User identities and ownership mapping (`Users`, `Files` tables)

## 3) Trust Boundaries
- Boundary A: External client -> API endpoints
  - Untrusted input enters through HTTP body, headers, route values, and multipart files.
- Boundary B: API process -> Database (SQLite)
  - Application trusts DB integrity but must validate all query inputs and constraints.
- Boundary C: API process -> Local file system (`Storage/uploads`)
  - File writes/reads occur with server permissions and require strict validation.
- Boundary D: Configuration boundary
  - JWT secret and runtime config from appsettings/environment should be protected.

## 4) High-Level Component Interactions
```mermaid
flowchart LR
    C[Client / Browser / Postman] -->|HTTPS + JSON| A[ASP.NET Core API]

    subgraph API[SecureFileService]
      P[Program.cs\nMiddleware Pipeline]
      AC[AuthController\n/api/auth]
      FC[FileController\n/api/files]
      AUTH[JWT AuthN/AuthZ]
      DBCTX[AppDbContext\nEF Core]
    end

    A --> P
    P --> AUTH
    AC --> DBCTX
    FC --> DBCTX
    FC --> FS[(Storage/uploads)]
    DBCTX --> SQL[(SQLite\nsecurefileservice.db)]

    C -->|Bearer token| AUTH
```

## 5) Architecture Notes (Code-Backed)
- Startup wiring and middleware are in `Program.cs`.
- JWT validation includes issuer, audience, and signature checks.
- Controllers implement request validation and response handling.
- `FileController` enforces owner-only download authorization.
- `AppDbContext` enforces unique username/email and user-file relationship.

## 6) Assumptions and Scope
- Single-node deployment with local SQLite and local disk storage.
- No external object storage/KMS in current scope.
- Role-based authorization is not implemented in this version.
