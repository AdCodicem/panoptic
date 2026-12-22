# 13. Database migrations: one command per deployment, never at startup

Date: 2026-12-22

## Status

Accepted

## Context

Panoptic stores its data in PostgreSQL through EF Core
([ADR 0003](0003-technology-stack.md)), and each module owns its part of the
model ([ADR 0011](0011-solution-structure.md)). Milestone
[M01](../milestones/M01.md) creates the first migration and has to settle how a
schema reaches a database, because every later deployment file, upgrade note
and backup procedure depends on it.

Applying migrations when the server starts is the shortest path, and the wrong
one here: several instances starting together would race, a server that can
alter its schema needs rights it should not hold while it answers requests, a
failed migration would leave an instance half-started behind the load
balancer, and an operator would have no moment to take a backup between "new
version installed" and "schema changed".

## Decision

- **One schema per module.** A module's `DbContext` maps its tables into a
  PostgreSQL schema named after the module (`organization`), with its own
  migrations history table (`__ef_migrations_history`) in that schema. A
  module never maps another module's tables.
- **Migrations are code-first and committed.** They are generated with
  `dotnet ef migrations add`, reviewed like any code, and live in the module
  (`Persistence/Migrations`). CI fails when the model changed and no
  migration was added (`dotnet ef migrations has-pending-model-changes`).
- **They are applied by a command, once per deployment.** `Panoptic.Server
  migrate` applies every module's pending migrations in dependency order and
  exits: with code 0 when the database is up to date, non-zero otherwise. It
  is the same binary and the same image as the server, so a version always
  ships with the migrations it needs. Deployment files run it before the
  server starts (a one-shot service in Docker Compose, a job or an init
  container on Kubernetes).
- **The server never changes the schema.** At startup it does not migrate.
  Its readiness check (`/health/ready`) fails while the database does not
  answer or a migration is pending, so an orchestrator does not send it
  traffic; its liveness check (`/health/live`) does not depend on the
  database.
- **Reference data a deployment cannot work without is part of a migration**
  (the default tenant of [ADR 0007](0007-single-tenant-first-tenant-ready-model.md)).
  Anything else is created through the product.
- **Migrations go forward.** A released migration is never edited or removed;
  a mistake is corrected by a new one. Going back to an earlier version means
  restoring the backup taken before the upgrade.

## Consequences

- An upgrade has an explicit step where the schema changes, which an operator
  can precede with a backup; the upgrade notes of a release say when a
  migration is long or not backward compatible.
- The command and the server can connect with different database roles: one
  that owns the schemas, one that only reads and writes rows. The deployment
  files of M01 use a single role; separating them is a hardening option.
- Rolling upgrades need each migration to stay compatible with the previous
  version of the server while both run. Until Panoptic supports several
  instances, an upgrade is: stop, migrate, start.
- A module that adds a context adds one line to the `migrate` command and its
  project to the CI check.
- The integration tests apply the real migrations to a real PostgreSQL, never
  `EnsureCreated`, so what is tested is what is deployed.
- Developers apply migrations to their local database with the same command;
  the local environment of M01 (Aspire) runs it for them.
