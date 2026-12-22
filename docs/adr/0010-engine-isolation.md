# 10. Engines are bundled and run as confined child processes

Date: 2026-12-22

## Status

Accepted

## Context

Engines read code Panoptic does not control, and they are third-party
programs ([ADR 0004](0004-orchestrate-engines-and-normalize.md)). A crafted
repository can attack the engine that parses it, and an engine release can be
compromised; both happened to widely used scanners in 2025 and 2026
([benchmark](../benchmark.md#supply-chain-and-data-risks)). The same engines
run in two places ([ADR 0005](0005-hybrid-analysis-execution.md)): on the
server's workers, next to credentials for every repository, and in a
project's pipeline, inside whatever container the pipeline provides.

Two ways to isolate an engine exist. Run each one in its own container, which
needs a container runtime the worker can drive: the Docker socket, which is
root on the host, or the Kubernetes API. Or ship the engines inside the
worker and scanner images and confine each run with the operating system's
own mechanisms.

## Decision

Engines are **bundled** in the worker and scanner images, each as an
unmodified, separate executable pinned by digest. The engine runner starts
every run as a **confined child process**:

- a dedicated unprivileged user, no new privileges, no capabilities;
- the code to analyze mounted read-only, one writable directory for the
  report, nothing else of the file system it does not need;
- no network, unless the engine's manifest declares a knowledge base it must
  reach, and then only that;
- an empty environment: no token, no credential, no variable of the worker;
- limits on time, memory, processes and output size.

The mechanism that enforces this (for example bubblewrap, nsjail, or Landlock
with seccomp) is chosen by a spike at the start of M04, which must prove it
on Docker, on Kubernetes under the restricted Pod Security Standard and on a
GitHub-hosted runner.

Where the environment forbids confinement, a worker refuses to run engines
unless an administrator explicitly accepts a degraded mode; the scanner in a
pipeline runs with a warning, since the pipeline already executes the
project's code.

Server-side runs never execute the project's own code: no dependency
installation, no build, no package manager script. An engine that needs them
runs in the project's pipeline only.

Running each engine as a **Kubernetes Job** is added as a second runner with
the Helm chart (M12), behind the same contract.

## Consequences

- One image starts everywhere: docker-compose, Kubernetes, a pipeline. No
  access to the Docker socket is ever needed.
- An engine's version changes with a Panoptic release, or through an opt-in
  engine an administrator installs; engines cannot be updated one by one.
- The images are large, since they carry several runtimes (Python, Node.js,
  Java, Ruby, PHP).
- Isolation is weaker than a virtual machine or a separate container with its
  own kernel namespaces everywhere; the degraded mode is visible and audited.
- Results of linters that would need the project's dependencies are poorer
  on the server than in the pipeline; each linter's server-side value is
  checked before it is enabled by default.

## Rejected alternatives

- **One container per engine from the start**: stronger isolation and
  independent updates, but the worker must hold a privilege (the Docker
  socket or rights on the Kubernetes API) that is itself the most valuable
  target, and it does not work inside most pipelines.
- **No isolation, trusting pinned engines**: the incidents of 2026 were
  compromises of pinned, popular scanners.
- **A virtual machine per analysis** (Firecracker, gVisor): the right answer
  for a hosted multi-tenant service, to reconsider with M21; too heavy a
  requirement for a self-hosted first version.
