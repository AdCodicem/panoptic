# 3. .NET 11, React with TypeScript, PostgreSQL

Date: 2026-12-21

## Status

Accepted

## Context

Panoptic is a server with an HTTP API, background workers that run analysis
engines, a command-line scanner and a web interface. It must store the
inventory and findings of more than 5,000 repositories with their history,
run in a single container for an evaluation and on Kubernetes at scale, and be
maintained by a small team.

The engines Panoptic orchestrates are written in Go, OCaml, Python, Java and
Rust. [ADR 0002](0002-license-and-third-party-engines.md) requires them to run
as separate processes, so the language of the engines does not constrain the
language of Panoptic.

## Decision

- The server, the workers and the scanner are written in C# on **.NET 11**,
  the current release when the project starts.
- The web interface is a single-page application in **React** with
  **TypeScript**, served by the server.
- **PostgreSQL** is the only supported database.

.NET 11 is a standard-term release, supported until 2028-11-14. The project
moves to each new .NET release within the support window of the one it
leaves, starting with .NET 12 (long-term support, expected November 2027).

## Consequences

- One language for the server, the workers and the scanner; the scanner can
  be published as a self-contained executable, so a pipeline needs no .NET
  runtime.
- A single database engine to test and to tune: partitioning, JSON columns
  and row-level security can be used without a common-denominator layer.
- Engines are invoked through their command line and their standard output
  formats. Nothing is gained from the Go libraries of Syft, Grype or Trivy,
  and nothing is lost when an engine is replaced.
- Companies standardized on SQL Server must run a PostgreSQL instance.

## Rejected alternatives

- **Go**: a single small binary and the option to embed several engines as
  libraries, which ADR 0002 rules out anyway.
- **TypeScript on the server**: one language across the stack, but weaker
  for the long-running, CPU-bound work of result ingestion.
- **Rust**: the best performance, at a development speed the project cannot
  afford.
- **SQL Server alongside PostgreSQL**: doubles the test matrix and limits
  queries to what both engines share.
