import { defineConfig, devices } from "@playwright/test";

// End-to-end tests run against the production build served by the real server
// (src/Panoptic.Server), so they test what is deployed, security headers
// included. They carry the accessibility check (axe), which needs a real
// browser to compute contrast. No database: the screen reads the version only.
const port = 4173;

export default defineConfig({
  testDir: "./e2e",
  fullyParallel: true,
  forbidOnly: Boolean(process.env.CI),
  retries: process.env.CI ? 2 : 0,
  reporter: process.env.CI ? [["github"], ["html", { open: "never" }]] : "list",
  use: {
    baseURL: `http://localhost:${String(port)}`,
    trace: "on-first-retry",
  },
  projects: [
    {
      name: "chromium",
      use: {
        ...devices["Desktop Chrome"],
        // A sandboxed development session ships its own Chromium build.
        ...(process.env.PLAYWRIGHT_CHROMIUM_EXECUTABLE
          ? {
              launchOptions: {
                executablePath: process.env.PLAYWRIGHT_CHROMIUM_EXECUTABLE,
              },
            }
          : {}),
      },
    },
  ],
  webServer: {
    command: `pnpm run build && dotnet run --project ../Panoptic.Server --no-launch-profile -- --webroot=${import.meta.dirname}/dist --urls=http://localhost:${String(port)}`,
    timeout: 180_000,
    port,
    reuseExistingServer: !process.env.CI,
  },
});
