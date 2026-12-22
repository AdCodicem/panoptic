import { readFile } from "node:fs/promises";
import { pathToFileURL } from "node:url";

import openapiTS, { astToString } from "openapi-typescript";
import { describe, expect, it } from "vitest";

// The client's types are committed, so that a change of the API shows in the
// diff of a pull request. This test keeps them honest: it regenerates them
// from the OpenAPI description the server's build wrote, and compares.
describe("schema.d.ts", () => {
  it("is what openapi-typescript generates from openapi.json", async () => {
    // Vitest runs from the application root (src/web).
    const folder = pathToFileURL(`${process.cwd()}/src/api/`);
    const description = new URL("openapi.json", folder);
    const committed = await readFile(new URL("schema.d.ts", folder), "utf8");

    const generated = astToString(await openapiTS(description));

    // The command line adds a banner comment above what the library returns;
    // nothing else may differ: the file is never edited by hand.
    const banner = /^\/\*\*\n(?: \*.*\n)* \*\/\n\n/;
    expect(
      committed.replace(banner, "").trim(),
      "Run `pnpm run api:generate` and commit src/api/schema.d.ts.",
    ).toBe(generated.trim());
  });
});
