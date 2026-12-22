import { renderHook, waitFor } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";

import { useServerVersion } from "./useServerVersion";

afterEach(() => {
  vi.unstubAllGlobals();
});

describe("useServerVersion", () => {
  it("returns the version the server answers", async () => {
    const fetch = vi.fn((request: Request) => {
      expect(new URL(request.url).pathname).toBe("/api/v1/version");
      return Promise.resolve(Response.json({ version: "0.4.2" }));
    });
    vi.stubGlobal("fetch", fetch);

    const { result } = renderHook(() => useServerVersion());

    await waitFor(() => {
      expect(result.current).toBe("0.4.2");
    });
  });

  it("stays undefined when the server answers an error", async () => {
    const fetch = vi.fn(() =>
      Promise.resolve(
        Response.json({ title: "Service Unavailable" }, { status: 503 }),
      ),
    );
    vi.stubGlobal("fetch", fetch);

    const { result } = renderHook(() => useServerVersion());

    await waitFor(() => {
      expect(fetch).toHaveBeenCalled();
    });
    expect(result.current).toBeUndefined();
  });
});
