# Contributing

Thank you for considering a contribution. This project follows GitHub Flow:
`main` is always releasable, work happens on short-lived branches, and every
change lands through a pull request that is squash-merged.

The project is at its framing stage: the repository holds documents and
tooling, and the first code arrives with milestone
[M01](docs/milestones/M01.md). The most useful contributions today are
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

Prerequisites today: Git and [pre-commit](https://pre-commit.com/) (or
[prek](https://github.com/j178/prek)). The .NET SDK and Node.js versions will
be pinned in the repository (`global.json`, `.nvmrc`) when the first code
lands.

## Build and test

There is nothing to build yet. The checks continuous integration runs are the
pre-commit hooks:

```bash
pre-commit run --all-files
```

They check the files' hygiene, look for secrets (gitleaks) and lint the
workflows (actionlint, zizmor).

## Pull request titles: Conventional Commits

Pull requests are squash-merged, and the title becomes the commit on `main`.
Releases and version numbers will be computed from those commits, so the title
must follow [Conventional Commits](https://www.conventionalcommits.org/):

```text
<type>[optional scope]: <description>
```

| Type | Use for | Releases |
| --- | --- | --- |
| `feat` | a new feature | a minor version |
| `fix` | a bug fix | a patch |
| `perf` | a performance improvement | a patch |
| `docs`, `refactor`, `test`, `build`, `ci`, `chore`, `style`, `revert` | everything else | nothing |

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

A decision that is costly to reverse is recorded in [`docs/adr/`](docs/adr/)
before the code that depends on it. Propose a new record, or one that
supersedes an existing record, in a pull request of its own.

## Code style

`.editorconfig` defines the baseline; each language's formatter and analyzers
will be added with its first code, and run both in the pre-commit hooks and in
CI. Everything in the repository is written in American English.
