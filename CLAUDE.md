# CLAUDE.md

Guidance for Claude Code in this repository. One rule per bullet: the fact or
the instruction, then why in one clause, with exact names.

## What this is

Panoptic is a self-hosted platform that supervises a portfolio of software
projects across a company and its subsidiaries: architecture, technologies,
licenses, code quality and security, with policies, dashboards and per-user
access rights. It orchestrates open-source analysis engines and normalizes
what they find; it deliberately writes no analyzer of its own.

Milestone M01 (`docs/milestones/M01.md`) laid the walking skeleton: the
server answers its health, its version and its OpenAPI description, serves
the web interface (one translated screen) and owns one table, and CI builds,
scans and starts its image and its Docker Compose deployment, and
`release.yml` publishes that image to GHCR on an approved dispatch.

## Commands

```bash
dotnet restore
dotnet build --configuration Release --no-restore      # warnings are errors
dotnet test --configuration Release --no-build         # unit, architecture and integration tests (PostgreSQL in Docker)
dotnet test --project tests/Panoptic.ArchitectureTests # one test project
dotnet format whitespace --folder --verify-no-changes  # the format check of CI; drop the flag to fix
dotnet tool restore                                    # once: dotnet-ef and the Aspire CLI (`dotnet aspire`)
dotnet ef migrations add <Name> --project src/Modules/Organization/Panoptic.Organization \
  --startup-project src/Panoptic.Server --output-dir Persistence/Migrations
dotnet run --project src/Panoptic.AppHost              # everything: PostgreSQL, migrations, server, interface, dashboard (Docker)
dotnet run --project src/Panoptic.Server -- migrate    # without Aspire: apply the migrations (ConnectionStrings__panoptic)
dotnet run --project src/Panoptic.Server               # without Aspire: the server, http://localhost:5096

cd src/web                          # the web interface; Node.js from .nvmrc, pnpm from package.json
pnpm install --frozen-lockfile
pnpm run format:check && pnpm run lint && pnpm run typecheck
pnpm run test                       # Vitest; test:coverage in CI
pnpm run build
pnpm run api:generate               # src/api/schema.d.ts from openapi.json, after a server build changed it
pnpm run test:e2e --trace off       # Playwright and axe, against the production build served by the .NET server
cd ../..

cd docs/website && npm ci --ignore-scripts && npm run typecheck && npm run build && cd ../..   # the documentation site; fails on a broken link
lychee --config lychee.toml --root-dir "$PWD" .        # the link check of every Markdown file (the docs-links job)

docker build -t panoptic:dev . && .github/scripts/container_smoke.sh panoptic:dev   # the image, started as CI starts it
.github/scripts/compose_smoke.sh panoptic:dev --render # deploy/compose with that image, as CI starts it; --render opens the interface in a browser

pre-commit run --all-files          # every hook lint.yml runs
gh actions-lock --no-narrow         # after changing a `uses:` in a workflow
npm ci --ignore-scripts && node .github/scripts/next-version.mjs   # the version the next release would get (needs every tag)
python3 .github/scripts/sync_tracking.py --repo AdCodicem/panoptic labels milestones dependencies   # plan only
```

CI runs the first five as the `dotnet-build` and `dotnet-format` jobs of
`ci.yml`, with `--coverage --coverage-output-format cobertura` on the tests,
`dotnet ef migrations has-pending-model-changes` and a check that the build
left `src/web/src/api/openapi.json` unchanged, the pnpm scripts as the
`web-*` jobs, and the image as the `container-*` jobs (build without a
credential, Grype scan failing on high and critical, smoke test) and
`compose-smoke` (the Compose deployment started with that image, its
interface rendered by `src/web/e2e/deployment.spec.ts`), the
documentation as `docs-build` and `docs-links`, and `coverage` sends the two
coverage reports to Codecov.

## Rules

- Pull request titles are Conventional Commits, because the squash commit
  decides the next version (`.releaserc.json`: `feat` a minor, `fix` and
  `perf` a patch, a breaking change a minor while in 0.x, a revert of a
  commit a patch, the rest nothing).
- Every commit is signed off (`git commit -s`) by the person who is its
  author: the `dco` job of `ci.yml` fails a pull request with an unsigned
  commit, or with one authored or signed off by Claude, which cannot certify
  the DCO.
- Never bump a version or write a changelog by hand: semantic-release owns
  both (`CHANGELOG.md`, the tags). The version lives in tags only; the image
  build stamps it (`--build-arg VERSION`).
- Merging publishes nothing, and no workflow but `release.yml` may hold a
  release credential. Its `release` job runs semantic-release with the
  release App's token only; its `publish` job holds the package write and
  the signing identity, builds nothing and runs nothing installed from a
  package registry: what it pushes is the archive `ci.yml` built, checked
  by checksum (`docs/adr/0016-release-jobs.md`).
- The root `package.json` is the release tooling only (`npm ci
  --ignore-scripts`); the interface's packages live in `src/web` (pnpm).
- Workflows pin actions by full SHA and are locked in
  `.github/workflows/actions.lock`: after changing a `uses:`, run
  `gh actions-lock --no-narrow`, since without the flag it rewrites the SHA
  pins into tags.
- `pre-commit install` once per clone (a cloud session's
  `.claude/hooks/session-start.sh` does it): a commit then runs the hooks
  `lint.yml` runs, actionlint and zizmor included.
- Everything is written in American English; the interface will be
  translatable and ship in English and French.
- Requirement identifiers in `docs/requirements.md` are stable: a dropped
  requirement keeps its number, because the roadmap and the tests refer to
  them.
- A decision that is hard to reverse gets a record in `docs/adr/`; an
  accepted record is superseded by a new one, never rewritten.
- Never add an engine, a rule pack or a knowledge base without placing it in
  a license class of `docs/adr/0002-license-and-third-party-engines.md`:
  several well-known ones cannot be redistributed.
- Never link an engine into Panoptic's code: engines run as separate
  processes behind the contract of
  `docs/adr/0004-orchestrate-engines-and-normalize.md`.
- Every feature that reads data ships with a test proving a user without the
  right sees none of it, aggregates included
  (`docs/adr/0008-access-control-model.md`), beyond the few fields
  `docs/adr/0018-visibility-across-projects.md` lets through.
- A project may have no repository and rest on declarations only
  (`docs/adr/0017-building-blocks-and-published-services.md`): never assume a
  source, a revision or an analysis, and show "not measured", never zero.
- Every feature that stores personal data declares it in the personal-data
  registry of M02, so that a user's export and the deletion of their account
  cover it (USR-10 of `docs/requirements.md`).
- Every policy, rule and default value is a setting of the organization tree,
  inherited and overridden within bounds, because subsidiaries differ: never a
  constant, nor an instance-wide option outside the list of PFO-9
  (`docs/requirements.md`).
- Every table that holds business data carries a tenant identifier
  (`docs/adr/0007-single-tenant-first-tenant-ready-model.md`): derive the
  entity from `TenantOwned`, or `TenantOwnershipTests` fails.
- The `Dockerfile` copies project files by name before restoring: add a new
  project the server references to its `COPY` lines. Base images stay pinned
  by digest; the final stage stays chiseled and non-root.
- Deployment files ship no default password or key and keep their hardening
  (read-only root file system, `cap_drop: ALL`, `no-new-privileges`); a
  secret reaches the server as a file (`Database:PasswordFile`), never as an
  environment variable. A change to `deploy/compose` updates its `README.md`.
- A vulnerability the image scan reports is fixed (a newer base or package);
  one that does not apply is ignored in `.grype.yaml` with its reason and a
  date, never by raising `severity-cutoff`.
- Aspire is for development only: `src/Panoptic.AppHost` is the only project
  with an `Aspire.*` package and nothing references it
  (`docs/adr/0014-local-development-with-aspire.md`); `DevelopmentOnlyTests`
  fails otherwise. A new service gets `builder.AddServiceDefaults()` and a
  line in `AppHost.cs`.
- The server never changes the schema: a model change ships with its
  migration, applied by `Panoptic.Server migrate`
  (`docs/adr/0013-database-migrations.md`). Never edit a released migration.
- The API client of the interface is generated: after changing an endpoint,
  build the server (it rewrites `src/web/src/api/openapi.json`), run
  `pnpm run api:generate` and commit both; never edit `schema.d.ts`.
- The Content-Security-Policy allows scripts and styles by nonce only
  (`src/Panoptic.Server/Hosting/SecurityHeaders.cs`): no inline script or
  style attribute in the interface, no `unsafe-inline` in the policy.
- Projects are created with the generators (`dotnet new`, `/dotnet:solution`)
  and packages added with `dotnet package add`, which writes the version to
  `Directory.Packages.props`: never a version in a project file.
- A module references `src/Shared/` and other modules' `Contracts` projects
  only, and exposes one public type, `<Module>Module`
  (`docs/adr/0011-solution-structure.md`): `tests/Panoptic.ArchitectureTests`
  fails otherwise. Add a new module's assembly to `ModuleEncapsulationTests`.
- A build warning is fixed, or suppressed where it fires with a
  justification; never a global `NoWarn`, never a weaker `NuGetAudit`.
- Every visible string of the interface goes through `t()` and exists in
  `src/web/src/i18n/en.ts` and `fr.ts`; colors, radius and fonts come from
  `src/web/src/theme.ts`, never from a literal in a component.
- Every screen of the interface is added to `src/web/e2e/accessibility.spec.ts`:
  the target is WCAG 2.2 AA (`docs/adr/0012-interface-foundations.md`).
- .NET tests are named `Method_should_do_something_when_triggered`, assert with
  AwesomeAssertions, and never test a private method.

## Issues and milestones

- `docs/roadmap.md` is the reference for the milestones; the Tracking workflow
  mirrors it to GitHub. Change the roadmap or a specification in
  `docs/milestones/`, never a milestone or a label on GitHub, because the next
  run puts it back.
- A row added to the roadmap's open questions opens a public discussion in
  Ideas once merged. Reword a subject only if needed: discussions are matched
  by title, so a new wording opens a second one, and the first is closed by
  hand.
- Labels come from `.github/labels.json`: `slice` for a slice of the milestone
  the issue is filed under, `debt` for a defect or missing piece recorded
  rather than fixed on the way, `review` for a milestone review or a finding it
  kept, `maintainer` for what only the maintainer can do (a setting, an
  account), plus the `area: *` labels. Add a label to that file, not on GitHub.
- File every issue under the milestone that will close it; one filed under no
  milestone goes stale after 60 days.
- Write dependencies in the issue body, one line each: `Blocked by: #12, #13`
  and `Blocks: #20`. The workflow turns them into GitHub's dependencies; never
  set those by hand.
- A pull request says `Closes #12` for each issue it completes and `Refs #12`
  for one it only advances; commits carry the same `Refs #12` footer.
- A milestone closes when its row says `done`, after its review slice
  (`docs/milestone-review.md`); a release does not close anything.

## OpenSSF claims: keep them true

The project aims at the OpenSSF Best Practices badge at the passing level and
at OSPS Baseline level 2. It is project 18669 on bestpractices.dev
(<https://www.bestpractices.dev/projects/18669>), and the README shows its
badge. Level 3 is out of reach with a single maintainer (OSPS-QA-07.01).

Every change that touches what a claim rests on updates its evidence in the
same pull request:

- A GitHub App, collaborator, environment, secret or permission added,
  changed or removed: `GOVERNANCE.md` (access table, rotation).
- A new entry point, network call, workflow trigger or release step:
  `docs/security-assessment.md` (attack surface, threats, review date) and
  `ARCHITECTURE.md` (actors, interfaces).
- A new dependency type, registry or license: `ARCHITECTURE.md`
  (dependencies) and `.github/dependency-review-config.yml`.
- A change to releases, support or verification: `SECURITY.md`.
- Never remove or weaken `gate`, `dco`, `dependency-review`, the code
  scanning check, the rulesets or the private reporting channel without the
  maintainer's decision, recorded in an ADR.
- To check for drift, run `/repo:compliance`.

## Layout

```text
Panoptic.slnx                 the .NET solution: src/ (host, development AppHost, Modules/, Shared/) and tests/
src/web/                      the web interface (React, TypeScript, Mantine), outside the solution
Directory.Build.props         settings shared by every project; Directory.Packages.props holds every version
docs/requirements.md          what the product must do, with stable identifiers
docs/benchmark.md             competing products and reusable engines
docs/roadmap.md               the milestones; docs/milestones/ holds their specifications
docs/website/                 the documentation site (Docusaurus), which reads docs/ where it is
docs/adr/                     decision records
docs/security-assessment.md   threats and attack surface
ARCHITECTURE.md               the target architecture
package.json, .releaserc.json the release tooling (semantic-release); .github/workflows/release.yml runs it
Dockerfile                    the image: the server with the built interface
deploy/compose/               the Docker Compose deployment, with its README
.github/                      workflows, issue forms, labels.json, scripts/ (sync_tracking.py, container_smoke.sh, compose_smoke.sh)
```

## Known traps

- The files of `docs/` are pages of the site and files GitHub renders: link
  between them with relative paths to the `.md` file, as everywhere else. A
  link that leaves `docs/` is pointed at GitHub by
  `docs/website/src/remark/repository-links.ts`. They are read as CommonMark:
  no MDX, no JSX. A new folder of `docs/` gets a `_category_.json`.
- `npm audit` in `docs/website` must stay at zero: Docusaurus pins old
  transitive packages, fixed with `overrides` in its `package.json`.
- A cloud session commits as Claude unless its environment sets
  `GIT_AUTHOR_NAME` and `GIT_AUTHOR_EMAIL`: ask the user for them, never pick
  an identity. The committer stays Claude, whose key signs the commits, and
  the `commit-msg` hook of `.claude/hooks/` puts the sign-off in the author's
  name.
- A cloud session has no Docker: start a local PostgreSQL and set
  `PANOPTIC_TEST_POSTGRES` and `ConnectionStrings__panoptic` (the AppHost,
  its test and the end-to-end tests use the latter), or the integration tests
  are skipped.
- The AppHost builds with the Aspire CLI through `dnx`, which sits next to
  `dotnet`: ASPIRE009 means `dnx` is not on the `PATH` (in a cloud session,
  `export PATH=$HOME/.dotnet:$PATH`).
- `dotnet run --project src/Panoptic.AppHost` hands over to `aspire run` and
  keeps running: stop it with `dotnet aspire stop`; `dotnet aspire describe`
  and `dotnet aspire otel traces server` read its state and telemetry.
- `dotnet package add --no-restore` writes `Version="*"` to
  `Directory.Packages.props`: pass `--version` or restore.

- `dotnet sln add` refuses some projects with "Solution folder already
  contains a project": pass `--solution-folder <folder>` and check
  `Panoptic.slnx` afterwards.
- In a cloud session Playwright's own browser download fails: run the
  end-to-end tests with
  `PLAYWRIGHT_CHROMIUM_EXECUTABLE=/opt/pw-browsers/chromium`. The session's
  Node.js may be older than `.nvmrc`.
- `scripts/latest_versions.py --write` of the `/repo:init` skill (the script
  is not in this repository) can raise an npm version published
  less than a day ago: pnpm then refuses the lock file, or adds a
  `minimumReleaseAgeExclude` entry to `pnpm-workspace.yaml`. Revert both and
  let Renovate bring the version later. It and `eslint --fix` can also leave the
  web application failing `pnpm run typecheck` (TypeScript 7 checks, tools use
  the TypeScript 6 API): run the type check after either.
- `AdCodicem.ValueObjects` accepts `Guid.Empty` in a `Guid` value object
  unless a validator refuses it, as `TenantId` does.
- `ARCHITECTURE.md` describes a target, not what exists: check the code
  before relying on a part it names.
- `LICENSE` is the verbatim Apache-2.0 text; the copyright line lives in
  `NOTICE`. Do not reformat or edit `LICENSE`.
- .NET 11 is a standard-term release supported until 2028-11-14: the move to
  .NET 12 is planned, not optional (`docs/adr/0003-technology-stack.md`).
- In a cloud session zizmor runs offline (`ZIZMOR_OFFLINE=true`): its online
  audits only run in `lint.yml`, so a workflow change can pass locally and
  fail there.
- `tracking.yml` runs on `main` and on issues, never on pull requests: a
  mistake in `docs/roadmap.md` shows only after the merge. Run the plan
  command above before merging a roadmap change.
