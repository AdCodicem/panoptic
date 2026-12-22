import createClient from "openapi-fetch";

import type { components, paths } from "./schema";

// Typed by schema.d.ts, which is generated from the server's OpenAPI
// description (openapi.json, written by the server's build): a route or a
// field the server does not have is a type error here.
const client = createClient<paths>({
  baseUrl: window.location.origin,
  // Looked up at each call, so that a test can replace it.
  fetch: (request) => globalThis.fetch(request),
});

export type VersionResponse = components["schemas"]["VersionResponse"];

export async function getServerVersion(
  signal?: AbortSignal,
): Promise<VersionResponse> {
  const { data, response } = await client.GET("/api/v1/version", {
    ...(signal ? { signal } : {}),
  });
  if (data === undefined) {
    throw new Error(
      `The server answered ${String(response.status)} for its version.`,
    );
  }
  return data;
}
