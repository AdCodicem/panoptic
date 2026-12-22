# 12. Interface foundations: Vite, Mantine, i18next, axe

Date: 2026-12-22

## Status

Accepted

## Context

[ADR 0003](0003-technology-stack.md) chose React with TypeScript for the web
interface, and decision D25 chose Mantine as its component library. Milestone
[M01](../milestones/M01.md) creates the application and has to settle what
every later screen builds on: the build tool, where the look is decided, how
strings are translated (the interface ships in English and in French, OPS-8),
how accessibility is checked (WCAG 2.2 level AA, assumption A5), which tools
test it and which browsers it supports.

The interface is a single-page application served by the server as static
files. It needs no server-side rendering.

## Decision

- **Build**: Vite, with the application in `src/web`, pnpm as the package
  manager, Node.js pinned by `.nvmrc` to the current LTS line, and strict
  TypeScript (`strict`, `noUncheckedIndexedAccess`,
  `exactOptionalPropertyTypes`).
- **Components and look**: Mantine. `src/web/src/theme.ts` is the only place
  that decides colors, radius and fonts; components use Mantine's tokens,
  never literal values. Styles are Mantine's own plus CSS modules. The
  interface follows the system's light or dark scheme. It uses the system
  font stack: no web font is bundled until a typeface is chosen with the
  first real screens.
- **Translation**: i18next with react-i18next. Every visible string goes
  through `t()`. `src/web/src/i18n/en.ts` is the reference catalog; every
  other catalog must have its type, so a missing or extra key is a type
  error, `t()` accepts known keys only, and a key missing at run time throws
  instead of falling back silently. The language is the one the user chose,
  else the browser's first supported one, else English, and `<html lang>`
  follows it.
- **Tests**: Vitest with jsdom and Testing Library for components, queried by
  role and accessible name; Playwright against the production build for
  end-to-end tests.
- **Accessibility**: axe (`@axe-core/playwright`) runs in the end-to-end
  tests, in a real browser so that contrast is computed, on every screen, in
  both languages and both color schemes, with the WCAG 2.0, 2.1 and 2.2 A and
  AA rule sets. A test seeds a violation and expects axe to report it, so the
  check cannot pass by inspecting nothing. Automated rules find only part of
  the problems: keyboard order and focus visibility get their own tests, and
  a manual pass with a screen reader stays part of a milestone review.
- **Lint and format**: ESLint with the strict type-checked typescript-eslint
  rules, and Prettier with its defaults.
- **Browsers**: the current and previous major versions of Chrome, Edge,
  Firefox and Safari, which is Vite's default target ("Baseline Widely
  Available"). No Internet Explorer, no legacy polyfills.

## Consequences

- A new screen costs one entry in the end-to-end accessibility test and its
  strings in two catalogs; forgetting either fails `gate`.
- Mantine's default "dimmed" text color does not reach 4.5:1: secondary text
  uses the theme's gray 7 (light) and dark 1 (dark) instead. The axe check
  catches a regression.
- A third language is a new catalog file that satisfies the reference type,
  plus one entry in `languages.ts`.
- The end-to-end job downloads a browser on every run; it is the slowest of
  the web jobs.
- There is no router yet: one screen needs none. It is added with the second
  screen (M02).

## Rejected alternatives

- **Next.js**: a server the interface does not need; the .NET server already
  serves the files.
- **LinguiJS or FormatJS**: both sound. i18next has the wider ecosystem, and
  typed catalogs give the compile-time guarantee that message extraction
  gives the others.
- **axe in jsdom only** (vitest-axe): jsdom computes no layout, so contrast
  and visibility rules cannot run there.
- **Biome or oxlint instead of ESLint and Prettier**: faster, but without the
  type-aware rules the project wants from the first commit.
