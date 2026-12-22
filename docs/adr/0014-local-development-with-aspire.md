# 14. Local development with Aspire, and nothing shipped depends on it

Date: 2026-12-22

## Status

Accepted

## Context

Decision D24 chose Aspire to start, in one command, everything a developer
needs: the server, the interface's development server and PostgreSQL, with
their telemetry in one place. Milestone [M01](../milestones/M01.md) adds it and
has to settle three things: what Aspire is allowed to touch, how its tooling
reaches a developer's machine and CI, and how the tests relate to it.

Aspire is a development-time orchestrator, not a runtime. Panoptic ships an
image run by Docker Compose and, later, a Helm chart; an operator must never
need Aspire, and a vulnerability in a development tool must never be one in
the product.

Since Aspire 17 a C# AppHost needs the Aspire CLI, which carries the
dashboard and the orchestrator: without it the AppHost does not build, and so
neither does the solution.

## Decision

- **One development-only project**, `src/Panoptic.AppHost`. It is the only
  project that references an `Aspire.*` package, it references the services
  by path, and nothing references it but its own tests. An architecture test
  fails otherwise, and checks that the server's dependency file names no
  Aspire assembly.
- **The AppHost runs what a deployment runs**, in the same order: PostgreSQL,
  then `Panoptic.Server migrate` to completion
  ([ADR 0013](0013-database-migrations.md)), then the server, which is healthy
  when `/health/ready` answers. The interface's Vite development server comes
  last and proxies `/api` to the server.
- **Service defaults carry no Aspire dependency.**
  `src/Shared/Panoptic.ServiceDefaults` gives every service OpenTelemetry
  (traces, metrics and logs, the PostgreSQL driver's spans included),
  resilient outgoing HTTP calls and service discovery. It reads standard
  configuration only: telemetry is exported when
  `OTEL_EXPORTER_OTLP_ENDPOINT` is set, and nothing happens otherwise. The
  same code serves the AppHost's dashboard in development and any collector
  in production. The server keeps its own health routes; the liveness route
  is not traced, the readiness route is.
- **The Aspire CLI is a local .NET tool**, pinned in `dotnet-tools.json` like
  `dotnet-ef` and resolved by the build through `dnx`
  (`AspireCliInvocationMode=Dnx`). Nobody installs anything by hand, everyone
  and CI use the same version, and Renovate updates it with the `Aspire.*`
  packages.
- **Two kinds of integration tests.** `tests/Panoptic.AppHost.IntegrationTests`
  starts the application through the AppHost and reads it from outside, as it
  is wired. `tests/Panoptic.Server.IntegrationTests` hosts the server in the
  test process against a PostgreSQL container, where a test needs to reach
  inside: apply migrations step by step, replace the web root, capture
  activities. Both run in CI.
- **A machine without a container runtime can still run everything**: when
  `ConnectionStrings:panoptic` is set, the AppHost uses that PostgreSQL
  instead of starting a container.
- **Aspire generates no deployment file.** The Compose file and the Helm
  chart are written and reviewed by hand in `deploy/`: they are a deliverable
  whose every line an operator reads, not an output of the development
  tooling.

## Consequences

- Building the solution downloads the Aspire CLI from nuget.org on first use
  (about a minute); `dotnet build` of the server alone, which the image does,
  does not.
- `dnx` ships with the .NET SDK and must be on the `PATH`, which the SDK's
  installers and `actions/setup-dotnet` ensure.
- Aspire releases often and its hosting packages bring many transitive
  dependencies; they are audited by the build like every other package, and a
  vulnerable one is pinned to a fixed version in `Directory.Packages.props`.
  None of them is in the image.
- The identity provider D24 mentions joins the AppHost with authentication
  (M02).
- The AppHost and the deployment files describe the same topology twice. The
  smoke test of the Compose file (M01) and the AppHost test keep each honest.
