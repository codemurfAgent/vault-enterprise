# Security Architecture

- JWT access tokens with short expiration.
- Hashed refresh tokens with rotation and reuse detection.
- RBAC at vault, folder and file level.
- Public share tokens stored as hashes.
- Optional share passwords stored with strong password hashing.
- Metadata encryption support through encrypted metadata columns.
- TLS in transit through NGINX/Ingress.
- Encryption at rest through object storage provider and SQL TDE where available.
- Audit trails for auth, file, share, device and admin events.
- Rate limiting for auth and public links.
- Antivirus and DLP hooks in upload completion pipeline.
- Suspicious activity detection from downloads, deletes and login anomalies.

