# AI Service Initialization Report (2026-12-18)

Repository: `nova-ai-service`, branch `develop`. Nothing was pushed; no history was rewritten.

## A. Executive summary
The service skeleton, model management and routing, tenant context storage, composition with caching, package publishing, the cross-tenant marketplace (access requests, import) and tests are implemented and committed in milestone order. The last full run of `dotnet test NovaCore.AI.slnx` passed: 81 unit tests and 46 integration tests, the latter against real local PostgreSQL, MongoDB and MinIO. The migrator ran successfully on an empty database.

Not exercised: real multi-tenant mode (separate tenant databases), a real OpenAI call, Docker image builds, Vault, Redis, Kafka. See section D.

## B. Milestone results
| Milestone | Commits |
|---|---|
| M0 skeleton | 937f512 gitignore, 0daa7ac solution skeleton, 153a3bf foundation, b182eae tests |
| M1/M2 models and routing | e88d8b5 implementation, d5831c7 and 2b4589c fixes, 57a14e5 tests |
| M3 context storage | 81eb7f0 domain, 9fcbb97 application, 99b389c persistence, 8dec489 infrastructure, 23c4bcd API, f50a0a1 fix, bc8ebb3 tests |
| M4 composition and cache | b3e7a54 domain, 5290fb5 application, c447959 persistence, 77d7938 API, d450213 fix, e255cfc tests |
| M5 packages | d1fbe73 domain, c40e751 application, 380a1cb persistence, 6e92099 API, 25bfe63 tests |
| M6 access and import | b7f5dcb domain, 59fa27a application, 488cd81 persistence, 9dd736b API, dfbce24 tests |
| M7 docs and report | 0d4b35d README, final commit below |

Known history wart: 153a3bf references a test project that is only committed in b182eae, so it does not build alone. Docs under `local-docs/` are gitignored by rule, so M0's documentation is not in git; `README.md` and this report are.

## C. Decisions needing review
Full text in `local-docs/architecture/decisions.md` (D01-D16). Those most worth a look:
- **D02 Marketplace in host MongoDB.** Alternative: platform PostgreSQL. Risk: no cross-collection transactions; publish is a state machine (D15) instead.
- **D10 Services instead of MediatR handlers.** Differs from content-service. Risk: inconsistency across repos; cost to convert is mechanical.
- **D12 No outbox or Kafka events.** Risk: other services cannot react to publish or import.
- **D13 Approval covers all versions of a package.** Alternative: per-version grants. Risk: publisher cannot limit later versions short of withdrawing.
- **D14 Import atomicity.** Single metadata transaction after copies; orphan objects possible only if metadata never saved, no cleanup job for them.
- **D08 Cache key built from file versions.** No explicit invalidation; the in-memory cache is per instance, so a Redis block is needed for several replicas.
- **D16 Tenant key in marketplace documents.** Never returned to clients.

## D. Known limitations
- **Multi-tenant isolation is only partly tested.** Tests swap `ITenantContext` per request, which proves the marketplace and storage namespace rules, but all tenants share one PostgreSQL database in tests. Per-tenant database routing was not exercised.
- OpenAI provider is verified only against a stubbed HTTP handler; the mock provider covers end-to-end paths.
- Dockerfiles for the API and migrator were not built (private NuGet feed needs a token).
- No authorization catalog seed for the new permission keys; they must be registered in the identity service.
- Purge worker is disabled in tests (`Jobs:Enabled=false`) and only tested through the service.
- Marketplace text search is a case-insensitive regex, not a text index; fine for small catalogs.
- Orphan assets of a failed publish or import are not garbage collected.
- No rate limits, quotas or virus scanning on uploads.
- Package assets are hashed by reading each object fully at publish time.

## E. Verification results (observed)
- `dotnet test NovaCore.AI.slnx`: UnitTests 81 passed, 0 failed; IntegrationTests 46 passed, 0 failed.
- `NovaCore.AI.DbMigrator` on a fresh database and bucket: migrations applied, MongoDB indexes created, MinIO bucket created, catalog seeded, exit code 0.
- Health endpoint returned Healthy during integration tests.
- Endpoint convention test (admin routes need permissions) passes.

## F. Git history
`git log --oneline` on `develop` lists the commits in section B, oldest to newest. `main` holds only the initial commit.

## G. Next actions
1. Run the service in true multi-tenant mode and add isolation tests across two tenant databases.
2. Register the permission keys in the identity service.
3. Decide D10, D12 and D13.
4. Build both images in CI and run the compose stack.
5. Add a cleanup job for orphan marketplace and import objects.
6. Replace the stubbed OpenAI test with a contract test against a sandbox key.
