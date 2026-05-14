# Vault Architecture

## System Context

```mermaid
flowchart LR
  User[Web/Desktop/Mobile User] --> Next[Next.js Frontend]
  Next --> Api[.NET 8 Vault API]
  Api --> Sql[(MSSQL)]
  Api --> Redis[(Redis)]
  Api --> Hangfire[Hangfire Workers]
  Api --> Storage[Storage Abstraction]
  Storage --> Local[Local Storage]
  Storage --> S3[S3/MinIO]
  Storage --> Azure[Azure Blob]
  Api --> Search[Search Abstraction]
  Search --> OpenSearch[OpenSearch/Elastic]
  Api --> Metrics[Prometheus Metrics]
  Metrics --> Grafana[Grafana]
```

## Backend Layers

```mermaid
flowchart TD
  Api[Vault.Api] --> Application[Vault.Application]
  Application --> Domain[Vault.Domain]
  Api --> Infrastructure[Vault.Infrastructure]
  Infrastructure --> Application
  Infrastructure --> Domain
```

## Key Design Decisions

- Clean Architecture keeps domain rules independent from storage, EF Core, Redis, Hangfire, and HTTP concerns.
- CQRS commands handle mutations such as multipart upload creation, file move, share revoke, and restore.
- Queries are optimized for virtualized file lists, infinite scrolling, and dashboard widgets.
- Storage is provider-agnostic through `IObjectStorageProvider`.
- Search is abstracted through `ISearchIndex` so OpenSearch/Elastic can be added without UI/API rewrites.
- Audit logging is mandatory for file, share, auth, device, and security events.

## Production Concerns

- Use private object keys and signed URLs.
- Keep file metadata encrypted where required.
- Store refresh tokens hashed.
- Scan uploads asynchronously through Hangfire.
- Generate previews/thumbnails out of request path.
- Partition activity logs and transfer events by month.
- Use CDN in front of public preview/download endpoints.

