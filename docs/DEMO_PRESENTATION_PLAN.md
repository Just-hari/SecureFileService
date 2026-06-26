# Demo and Presentation Plan (10 Minutes)

## Time Plan
- 0:00-1:30: System overview
- 1:30-4:00: Architecture and trust boundaries
- 4:00-6:00: Key security design decisions
- 6:00-9:00: Live demo
- 9:00-10:00: Limitations and next improvements

## Slide/Story Outline
1. Problem and Purpose
- Goal: secure user authentication + secure user-owned file storage API.
- Why security matters: identity and private file assets.

2. Architecture (show diagram from `docs/ARCHITECTURE.md`)
- Client -> API -> DB and file storage
- Trust boundaries and untrusted input entry points

3. Threat Model Summary (from `docs/THREAT_MODEL.md`)
- Highlight high-impact threats: token misuse, brute force, malicious uploads

4. Mitigation Mapping (from `docs/MITIGATION_MAPPING.md`)
- Show current controls and planned hardening with tradeoffs

## 2-3 Key Security Decisions to Highlight
1. BCrypt password hashing and registration password policy.
2. JWT-based authentication with issuer/audience/signature checks.
3. Owner-only file download enforcement to prevent cross-user file access.

## Live Demo Script (about 3 minutes)

### Step A: Register
- `POST /api/auth/register`
- Show valid registration payload and success response.

### Step B: Login
- `POST /api/auth/login`
- Copy JWT token from response.

### Step C: Authorized Upload
- Use Bearer token in Swagger.
- `POST /api/files/upload` with a small `.txt` or `.pdf` file.
- Show returned `fileId`.

### Step D: Authorized Download
- `GET /api/files/download/{fileId}` with same token.
- Show successful file response.

### Step E: Unauthorized/Forbidden Case
- Try request without token or with another user context.
- Show `401`/`403` behavior.

## Optional Recorded Demo Checklist
- Start with clean DB or known test data.
- Keep sample files ready in advance.
- Avoid environment setup delays during recording.
- Keep one backup recording in case of live demo issues.

## Closing Statement
The system demonstrates secure API fundamentals with practical controls already in code and a clear hardening path for production security maturity.
