import { createTheme, type MantineColorsTuple } from "@mantine/core";

// The one place the interface's look is decided. Components use Mantine's
// tokens (colors, spacing, radius), never literal values.

// A deep survey blue. Shade 7 on white and shade 3 on the dark background both
// exceed the 4.5:1 contrast WCAG 2.2 AA asks of text.
const survey: MantineColorsTuple = [
  "#eef4fa",
  "#d9e5f1",
  "#b1c9e2",
  "#86abd3",
  "#6292c6",
  "#4b82bf",
  "#3d79bb",
  "#1f5c99",
  "#184a7d",
  "#12355b",
];

export const theme = createTheme({
  primaryColor: "survey",
  primaryShade: { light: 7, dark: 3 },
  colors: { survey },
  defaultRadius: "sm",
  fontFamily:
    'system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", sans-serif',
  headings: { fontWeight: "650" },
  // Focus rings on keyboard navigation only, always visible when they apply.
  focusRing: "auto",
});
