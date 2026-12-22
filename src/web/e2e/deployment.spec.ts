import { expect, test } from "@playwright/test";

// What a deployment must show: the interface, in English and in French, with
// the version of the server it talks to. The end-to-end job runs it against
// the build of the runner; with PANOPTIC_BASE_URL (playwright.config.ts) the
// compose-smoke job runs it against the Compose deployment, so against the
// interface the image built and the server serves there.
const screens = [
  { language: "en", heading: "About Panoptic" },
  { language: "fr", heading: "À propos de Panoptic" },
] as const;

for (const { language, heading } of screens) {
  test(`the deployed interface shows the server's version (${language})`, async ({
    page,
    request,
  }) => {
    const errors: string[] = [];
    page.on("pageerror", (error) => errors.push(error.message));
    const response = await request.get("/api/v1/version");
    expect(response.ok()).toBe(true);
    const { version } = (await response.json()) as { version: string };
    expect(version).toMatch(/^\d+\.\d+\.\d+/);

    await page.addInitScript((value) => {
      window.localStorage.setItem("panoptic.language", value);
    }, language);
    await page.goto("/");

    await expect(
      page.getByRole("heading", { level: 1, name: heading }),
    ).toBeVisible();
    await expect(page.locator("html")).toHaveAttribute("lang", language);
    await expect(page.getByText(version, { exact: true })).toBeVisible();
    expect(errors).toEqual([]);
  });
}
