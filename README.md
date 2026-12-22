# novacore-ai-service

A centralized AI platform for NovaCore, providing AI model management, intelligent model routing, tenant-specific knowledge context management, reusable context composition, and a shared marketplace for discovering, packaging, and distributing AI-powered knowledge resources.

## Place in NovaCore
**Serves:** `nova-ai-studio` (models, routing, context files, configurations, marketplace, packages) and any service that needs composed context for an AI call (chat `useContext`).
**Does not own:** user accounts, chat transport (chat service), general file storage (storage service); it keeps its own object storage for context files.
**Used by:** `nova-ai-studio`, the chat service, other apps that call the internal compose endpoint.

## Capabilities
- **Models**: platform catalog and defaults (host MongoDB), tenant defaults, per-feature overrides, encrypted tenant provider credentials. Resolution: override, tenant default, platform default; no silent fallback.
- **Context**: per-tenant folders and files in MinIO/S3 (two-step signed upload, immutable versions, soft delete and purge), tags, categories, search, bulk operations, audit trail.
- **Composition**: rule based configurations (folder, file, category, tag selectors) assigned to application and feature, token budget, cached result, `/internal/ai/context/compose` and `useContext` on chat.
- **Packages**: draft packages, immutable published versions (manifest plus copied assets).
- **Marketplace**: discovery with filters, access requests approved by the publisher tenant, idempotent import that clones files into the importing tenant.

## Layout
`src/NovaCore.AI.{API,Application,Domain,Infrastructure,Persistence,DbMigrator}`, tests in `tests/`.

## Local development
1. Start dependencies: `docker compose -f deploy/local/docker-compose.yml up -d` (PostgreSQL, MongoDB, MinIO).
2. Apply schema, bucket and seed: `dotnet run --project src/NovaCore.AI.DbMigrator`.
3. Run the API: `dotnet run --project src/NovaCore.AI.API` (Swagger route prefix `/api/ai`).
4. Tests: `dotnet test NovaCore.AI.slnx`. Integration tests use the local PostgreSQL, MongoDB and MinIO with their own database and bucket per run.

Secrets (`AiCredentials:EncryptionKey`, provider keys, JWT key) come from Vault or `appsettings.Development.secret.json`; development defaults are in `appsettings.Development.json`.

## API groups (all under `/admin` unless noted)
- `ai/models`, `ai/config`: catalog, defaults, overrides, credentials, resolve preview.
- `context/folders|files|configurations|assignments|bulk`: context management and compose preview.
- `packages`: drafts, publish, my packages, imports, withdraw and relist.
- `marketplace`: search, package detail, versions, access requests (request, list, approve, reject, cancel).
- `/internal/ai/chat`, `/internal/ai/context/compose`: service to service.

Permissions: `ai-service:models:*`, `ai-service:configs:*`, `ai-service:contexts:*`, `ai-service:packages:*`, `ai-service:marketplaces:*`, `ai-service:executions:execute`.

## Tasks
Open and done work is tracked in `Tasks/README.md`.
