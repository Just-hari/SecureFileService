# Mitigation Design (Threat -> Mitigation)

## Mapping Table

| Threat ID | Chosen Mitigation(s) | Current Status | Justification and Tradeoffs |
|---|---|---|---|
| T1 | Add request rate limiting and login attempt throttling; optional lockout window | Planned | Strongly reduces online guessing; may increase false positives for shared IPs. |
| T2 | Enforce HTTPS, short token lifetime, secure token storage on client, optional refresh-token rotation | Partial (1h token exists) | Limits blast radius of stolen token; shorter TTL increases re-auth frequency. |
| T3 | Move JWT key to environment secret store; rotate key periodically | Planned | Protects signing material; key rotation adds operational complexity. |
| T4 | Validate MIME signature (magic bytes), quarantine suspicious files, optional AV scanning | Partial (extension + size only) | Content-based checks detect disguised payloads; scanning adds CPU/time cost. |
| T5 | Per-user quotas, global upload throughput limits, monitoring/alerts | Planned | Controls storage/CPU abuse; quota management adds bookkeeping logic. |
| T6 | Keep strict owner checks (already present); use non-enumerable IDs (GUID) for public references | Partial (owner check present) | Owner checks are core protection; GUIDs reduce enumeration attempts. |
| T7 | Restrict CORS to known frontend origins by environment | Planned | Shrinks browser attack surface; requires env-specific configuration. |
| T8 | Return generic 5xx messages; log details server-side only | Partial (one endpoint returns details) | Preserves observability while reducing attacker reconnaissance. |
| T9 | Encrypt files at rest (AES-GCM per file key or platform DPAPI/KMS) | Planned | Protects data if disk is accessed; introduces key management complexity. |

## Existing Security Controls in Code
- Password hashing with BCrypt.
- Password complexity policy on registration.
- JWT signature, issuer, and audience validation.
- Authentication and authorization middleware enabled.
- File size and extension allow-list.
- Ownership authorization for download.

## Prioritized Next Steps
1. Move secrets out of `appsettings.json` and enforce HTTPS in deployment.
2. Add rate limiting on auth and upload endpoints.
3. Replace extension-only validation with content-type signature checks.
4. Remove internal exception details from API responses.
5. Tighten CORS by environment.
