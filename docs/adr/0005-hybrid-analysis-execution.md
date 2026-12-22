# 5. Analyses run both in pipelines and on the server

Date: 2026-12-21

## Status

Accepted

## Context

There are two places an analysis can run. In the project's pipeline, as
SonarQube does: the server never sees the code, results arrive with each pull
request, and the build is available. Or on the server, which clones
repositories itself: no project has to change anything, but the server needs
read access to every repository and carries the whole computing load.

A portfolio of thousands of repositories contains both actively developed
projects with pipelines and dormant ones nobody will touch to add a step, and
the dormant ones are often where obsolescence and vulnerabilities accumulate.

## Decision

Panoptic supports both, with the same engine runner:

- **Push**: a scanner, shipped as an image and as a command-line tool, runs
  in the project's pipeline, executes the engines, evaluates the policy,
  comments on the pull request and sends its results to the server.
- **Pull**: the server's workers clone repositories on a schedule or on a
  webhook, run the same engines and store the results.

A project uses either or both. What needs a successful build (compiler-based
analyzers, test coverage) is only available in push mode.

## Consequences

- The runner is one library used by the scanner and by the workers, so both
  modes produce the same results for the same engines and inputs.
- Pull mode makes the server a holder of read access to all source code: the
  workers that clone and analyze are the most exposed part of the system and
  are isolated accordingly ([security assessment](../security-assessment.md)).
- Results for one project can come from both modes and from imports; they
  are reconciled by revision and by fingerprint.
- Workers have to scale independently of the server.

## Rejected alternatives

- **Pipeline only**: nothing to show for a project until someone edits its
  pipeline, which defeats a portfolio view.
- **Server only**: no build, so no coverage and no compiler-based analysis,
  and pull request feedback that depends on the server's queue.
