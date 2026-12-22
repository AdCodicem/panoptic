import AxeBuilder from "@axe-core/playwright";
import { expect, type Page, test } from "@playwright/test";

// WCAG 2.2 level AA, the project's target (docs/adr/0012-interface-foundations.md).
const tags = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"];

async function violations(page: Page) {
  const results = await new AxeBuilder({ page }).withTags(tags).analyze();
  return results.violations.map(
    (violation) =>
      `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`,
  );
}

const screens = [
  { language: "en", heading: "About Panoptic" },
  { language: "fr", heading: "À propos de Panoptic" },
] as const;

for (const { language, heading } of screens) {
  for (const colorScheme of ["light", "dark"] as const) {
    test(`the screen has no accessibility violation (${language}, ${colorScheme})`, async ({
      page,
    }) => {
      await page.emulateMedia({ colorScheme });
      await page.addInitScript((value) => {
        window.localStorage.setItem("panoptic.language", value);
      }, language);
      await page.goto("/");
      await expect(
        page.getByRole("heading", { level: 1, name: heading }),
      ).toBeVisible();
      await expect(page.locator("html")).toHaveAttribute("lang", language);
      await expect(page.locator("html")).toHaveAttribute(
        "data-mantine-color-scheme",
        colorScheme,
      );
      // The version comes from the server, through the generated API client.
      await expect(page.getByText(/^\d+\.\d+\.\d+/)).toBeVisible();

      expect(await violations(page)).toEqual([]);
    });
  }
}

test("the screen has no accessibility violation with the navigation open on a phone", async ({
  page,
}) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto("/");
  await page.getByRole("button", { name: "Open navigation" }).click();
  await expect(page.getByRole("link", { name: "About" })).toBeVisible();

  expect(await violations(page)).toEqual([]);
});

// Proves the check can fail: without this, an analysis that silently inspects
// nothing would pass forever.
test("the check reports a seeded violation", async ({ page }) => {
  await page.goto("/");
  await page.getByRole("main").evaluate((main) => {
    const image = document.createElement("img");
    image.src = "/favicon.svg";
    main.append(image);
    const text = document.createElement("p");
    text.textContent = "Unreadable";
    text.style.color = "#bbbbbb";
    text.style.backgroundColor = "#ffffff";
    main.append(text);
  });

  const found = await violations(page);

  expect(found.some((line) => line.startsWith("image-alt"))).toBe(true);
  expect(found.some((line) => line.startsWith("color-contrast"))).toBe(true);
});

test("the keyboard reaches the skip link first, then the content", async ({
  page,
}) => {
  await page.goto("/");
  await expect(page.getByRole("heading", { level: 1 })).toBeVisible();
  await page.keyboard.press("Tab");
  const skip = page.getByRole("link", { name: "Skip to content" });
  await expect(skip).toBeFocused();
  await expect(skip).toBeInViewport();

  await page.keyboard.press("Enter");

  await expect(page.getByRole("main")).toBeFocused();
});

test("the page runs under its Content Security Policy without a violation", async ({
  page,
}) => {
  const problems: string[] = [];
  page.on("console", (message) => {
    if (message.type() === "error") {
      problems.push(message.text());
    }
  });
  page.on("pageerror", (error) => {
    problems.push(error.message);
  });

  const response = await page.goto("/");
  await expect(page.getByRole("heading", { level: 1 })).toBeVisible();
  await expect(page.getByText(/^\d+\.\d+\.\d+/)).toBeVisible();

  const policy = response?.headers()["content-security-policy"] ?? "";
  expect(policy).toContain("default-src 'self'");
  expect(policy).not.toContain("unsafe-inline");
  expect(policy).not.toContain("unsafe-eval");
  expect(problems).toEqual([]);
});
