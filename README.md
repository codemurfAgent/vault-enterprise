# Vault Enterprise Platform

Premium enterprise cloud/NAS storage vault platform.

## Stack

- Frontend: Next.js 15, React, TypeScript, TailwindCSS, shadcn-style primitives, Zustand, TanStack Query, Framer Motion
- Backend: .NET 8 Web API, Clean Architecture, CQRS, MediatR, EF Core, MSSQL, Redis, Hangfire, JWT
- Storage: S3-compatible abstraction, local provider, Azure Blob provider, MinIO-ready
- Infra: Docker Compose, NGINX, Kubernetes-ready manifests, Helm chart skeleton, Prometheus/Grafana, Serilog

## Structure

```text
frontend/                 Next.js application
backend/src/Vault.Api     API layer
backend/src/Vault.Application
backend/src/Vault.Domain
backend/src/Vault.Infrastructure
docs/                     architecture, database, API contracts
infra/                    Docker, Kubernetes, Helm, monitoring
```

## Local Frontend

```powershell
cd C:\Users\abhis\Desktop\vault-enterprise\frontend
npm install
npm run dev
```

## Backend

The .NET 8 SDK is required to build locally:

```powershell
dotnet restore
dotnet build
dotnet run --project backend/src/Vault.Api
```

The backend source is generated, but the current machine only exposed the .NET runtime during this session, not the SDK CLI.

