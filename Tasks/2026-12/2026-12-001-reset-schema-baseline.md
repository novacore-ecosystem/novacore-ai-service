# 2026-12-001 Replace all migrations with one baseline
- Status: pending
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
After the owner confirms the Postgres design is stable: delete every existing EF migration and generate a single initial migration, so later changes start from a clean schema.

## Where
nova-ai-service DbMigrator / Persistence migrations folder

## Reuse check
-

## Notes
Pending by the owner's decision (2026-12-22). Do not run before the design is confirmed. Existing dev databases must be recreated afterwards. Account and tenant services already have a single migration and need nothing.
