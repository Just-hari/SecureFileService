# Threat Modeling

## Method
A lightweight STRIDE-style analysis was applied to the existing data flow:
- Client input -> API controllers
- API -> DB
- API -> local file storage
- Identity lifecycle (register/login/token use)

## Threat Table

| ID | Threat | Category | Why It Matters Here | Potential Impact |
|---|---|---|---|---|
| T1 | Credential stuffing and brute-force login attempts | Spoofing | Login endpoint is public and currently has no lockout/rate limit. | Account takeover |
| T2 | Token theft or misuse | Spoofing/Information Disclosure | JWT grants direct access to protected file operations until expiration. | Unauthorized file access |
| T3 | Weak secret management for JWT key | Tampering/Spoofing | JWT key in config file can be leaked through repo or host compromise. | Forged tokens, full auth bypass |
| T4 | Malicious file upload (polyglot/malware payload) | Tampering | Extension checks alone do not verify file content safety. | Malware storage/distribution, reputational risk |
| T5 | Denial of service via large/many uploads | DoS | Size limit exists, but repeated valid requests can still consume storage/CPU. | Service degradation |
| T6 | Insecure direct object reference attempts (`fileId` guessing) | Elevation/Information Disclosure | Download uses sequential IDs, so attacker may probe resources. | Data leakage if ownership checks fail |
| T7 | Overly permissive CORS in production | Information Disclosure | `AllowAnyOrigin/Method/Header` can enable risky browser-based cross-origin access patterns. | Increased attack surface |
| T8 | Verbose internal error details | Information Disclosure | Returning exception details can reveal internals useful to attackers. | Reconnaissance and exploit aid |
| T9 | File confidentiality at rest | Information Disclosure | Uploaded files are currently plaintext on disk. | Data exposure on host compromise |

## Relevance Narrative
- The project is security-sensitive because it handles identity and user-owned files.
- The most critical assets are JWT trust material, user credentials, and uploaded files.
- Threats T1-T3 directly target identity trust. T4-T6 target file security boundaries. T7-T9 target deployment hardening and data confidentiality.
