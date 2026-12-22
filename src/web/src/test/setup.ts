// Loaded before every test file (vite.config.ts, test.setupFiles).
import "@testing-library/jest-dom/vitest";

import { cleanup } from "@testing-library/react";
import { afterEach, vi } from "vitest";

// Testing Library unmounts after each test only when test globals are on; they are not.
afterEach(() => {
  cleanup();
  window.localStorage.clear();
});

// jsdom implements neither; Mantine reads the color scheme and observes sizes.
window.matchMedia = vi.fn().mockImplementation((query: string) => ({
  matches: false,
  media: query,
  onchange: null,
  addEventListener: vi.fn(),
  removeEventListener: vi.fn(),
  addListener: vi.fn(),
  removeListener: vi.fn(),
  dispatchEvent: vi.fn(),
}));

window.ResizeObserver = class {
  observe() {
    // Nothing to observe in jsdom.
  }
  unobserve() {
    // Nothing to observe in jsdom.
  }
  disconnect() {
    // Nothing to observe in jsdom.
  }
};
