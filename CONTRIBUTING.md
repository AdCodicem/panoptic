# Contributing

Thank you for considering a contribution. This project follows GitHub Flow:
`main` is always releasable, work happens on short-lived branches, and every
change lands through a pull request that is squash-merged.

The project is at an early stage: milestone
[M01](docs/milestones/M01.md) laid the skeleton of the application, which is
released but analyzes nothing yet. The most useful contributions today are
corrections to the [benchmark](docs/benchmark.md), challenges to the
[requirements](docs/requirements.md) and the [decision records](docs/adr/),
and answers to the [roadmap](docs/roadmap.md)'s open questions.

## Report a bug or ask for a feature

1. Search the [open issues](https://github.com/AdCodicem/panoptic/issues) first.
2. Open an issue with the **Bug report** or **Feature request** form:
   <https://github.com/AdCodicem/panoptic/issues/new/choose>. For a bug, give
   the version, what you did, what you expected and what happened, and the
   smallest reproduction.
3. Questions and ideas go to
   [Discussions](https://github.com/AdCodicem/panoptic/discussions).

A security problem never goes in a public issue: follow [SECURITY](SECURITY.md).

## Set up

```bash
git clone https://github.com/AdCodicem/panoptic.git
cd panoptic
pre-commit install   # or: prek install
```

Prerequisites: Git, [pre-commit](https://pre-commit.com/) (or
[prek](https://github.com/j178/prek)), the .NET SDK that `global.json` pins,
and for the web interface the Node.js line that `.nvmrc` pins with
[pnpm](https://pnpm.io/) (the version in `src/web/package.json`).

## Build and test

```bash
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
dotnet format whitespace --folder --verify-no-changes
pre-commit run --all-files
```

The web interface lives in `src/web`:

```bash
cd src/web
pnpm install --frozen-lockfile
pnpm run format:check && pnpm run lint && pnpm run typecheck
pnpm run test
pnpm run build
pnpm exec playwright install chromium   # once
pnpm run test:e2e
```

To run the application, with Docker running:

```bash
dotnet run --project src/Panoptic.AppHost
```

It starts PostgreSQL, applies the migrations, then starts the server and the
interface with hot reload, and prints the address of the Aspire dashboard:
resources and their logs, traces, metrics. Stop it with `Ctrl+C` or
`dotnet aspire stop`. The first run asks to trust the development
certificate (`dotnet dev-certs https --trust`). Aspire is a development tool
only: the image and the deployment files do not use it
([ADR 0014](docs/adr/0014-local-development-with-aspire.md)).

The build treats warnings as errors: analyzers, the code style of
`.editorconfig` and known vulnerabilities in NuGet packages all fail it. The
tests include architecture tests that keep the modules apart
([ADR 0011](docs/adr/0011-solution-structure.md)) and integration tests that
run the server against a real PostgreSQL: they start a container, so Docker
must be running; without it they are skipped on your machine and fail in
continuous integration. To use a PostgreSQL that already runs instead, set
`PANOPTIC_TEST_POSTGRES` to its connection string. The pre-commit hooks check
the files' hygiene, look for secrets (gitleaks) and lint the workflows
(actionlint, zizmor). The end-to-end tests of the interface include an
accessibility check (axe, WCAG 2.2 AA) on every screen, in English and in
French ([ADR 0012](docs/adr/0012-interface-foundations.md)). Continuous
integration runs all of it.

## Pull request titles: Conventional Commits

Pull requests are squash-merged, and the title becomes the commit on `main`.
Releases and version numbers are computed from those commits, so the title
must follow [Conventional Commits](https://www.conventionalcommits.org/):

```text
<type>[optional scope]: <description>
```

| Type | Use for | Releases |
| --- | --- | --- |
| `feat` | a new feature | a minor version |
| `fix` | a bug fix | a patch |
| `perf` | a performance improvement | a patch |
| `docs`, `refactor`, `test`, `build`, `ci`, `chore`, `style`, `revert` | everything else | nothing; a revert that names the commit it reverts (`git revert`) releases a patch |

A breaking change adds `!` after the type (`feat!: drop the v1 API`) or a
`BREAKING CHANGE:` footer. While the version is 0.x it releases a minor
version, afterwards a major one. CI checks every pull request title.

## Sign off your commits (DCO)

Every commit must certify the [Developer Certificate of Origin](https://developercertificate.org):
that you wrote it, or otherwise have the right to submit it under the
project's license. Sign off with `-s`, which adds a `Signed-off-by` line with
your name and email:

```bash
git commit -s -m "fix: handle an empty input"
```

The `DCO` check fails a pull request with an unsigned commit. To sign off
the commits of a branch already pushed:

```bash
git rebase --signoff origin/main
git push --force-with-lease
```

Commits made by the project's GitHub Apps (Renovate, the release App) are
exempt; merges made in GitHub's interface are signed off by GitHub.

An assistant cannot certify the DCO: you do, for what it wrote with you. Be
the author of the commit and sign it off yourself; a `Co-Authored-By` line may
name the assistant. The `DCO` check refuses a commit authored or signed off by
Claude. In a cloud session of Claude Code, set your identity once in the
[environment variables](https://code.claude.com/docs/en/cloud-environments#set-environment-variables)
of your cloud environment, with the email address you want to show publicly:

```text
GIT_AUTHOR_NAME=Your Name
GIT_AUTHOR_EMAIL=you@example.com
```

`git commit -s` then signs off in your name
(`.claude/hooks/session-start.sh`). To take over the commits of a branch that
Claude authored, from such a session:

```bash
git rebase --exec 'git commit --amend --no-edit --reset-author -s' origin/main
git push --force-with-lease
```

## Pull requests

1. Branch from `main`.
2. Keep each pull request to one logical change.
3. Add or update tests for every behavior change.
4. Run the pre-commit hooks before pushing; CI runs them too.
5. Fill in the pull request template: `Closes #12` for each issue the pull
   request completes, `Refs #12` for one it only advances.

Tests run on every pull request, behind the `gate` check, and a change of
behavior comes with the tests that show it.

## Issues and milestones

The work is planned in [docs/roadmap.md](docs/roadmap.md): one row per
milestone, mirrored to GitHub milestones by the Tracking workflow. Change the
roadmap or a specification in `docs/milestones/`, never a milestone or a label
on GitHub.

## Decisions

The documents of `docs/` are also the pages of the
[documentation site](https://adcodicem.github.io/panoptic/): CI builds it on
every pull request and fails on a link that leads nowhere
(`cd docs/website && npm ci --ignore-scripts && npm run build`).

A decision that is costly to reverse is recorded in [`docs/adr/`](docs/adr/)
before the code that depends on it. Propose a new record, or one that
supersedes an existing record, in a pull request of its own.

## Code style

`.editorconfig` defines the baseline. For C#, the build enforces the style
and naming rules and CI checks whitespace with `dotnet format`. The web
interface is formatted by Prettier and linted by ESLint (`pnpm run format`,
`pnpm run lint`). Everything in the repository is written in American English.
