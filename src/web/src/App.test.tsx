import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import App from "./App";
import { createI18n } from "./i18n";

// The server is not there: the screen shows the version as not available.
vi.stubGlobal(
  "fetch",
  vi.fn(() => Promise.reject(new TypeError("Failed to fetch"))),
);

describe("App", () => {
  it("renders the screen in English", () => {
    render(<App i18n={createI18n("en")} />);

    expect(
      screen.getByRole("heading", { level: 1, name: "About Panoptic" }),
    ).toBeVisible();
    expect(
      screen.getByRole("navigation", { name: "Main navigation" }),
    ).toBeVisible();
    expect(screen.getByRole("link", { name: "About" })).toHaveAttribute(
      "aria-current",
      "page",
    );
    expect(screen.getByText("Not available")).toBeVisible();
    expect(document.documentElement).toHaveAttribute("lang", "en");
  });

  it("renders the screen in French", () => {
    render(<App i18n={createI18n("fr")} />);

    expect(
      screen.getByRole("heading", { level: 1, name: "À propos de Panoptic" }),
    ).toBeVisible();
    expect(
      screen.getByRole("navigation", { name: "Navigation principale" }),
    ).toBeVisible();
    expect(screen.getByText("Non disponible")).toBeVisible();
    expect(document.documentElement).toHaveAttribute("lang", "fr");
  });

  it("switches language and remembers the choice", async () => {
    const user = userEvent.setup();
    render(<App i18n={createI18n("en")} />);

    await user.selectOptions(
      screen.getByRole("combobox", { name: "Language" }),
      "fr",
    );

    expect(
      screen.getByRole("heading", { level: 1, name: "À propos de Panoptic" }),
    ).toBeVisible();
    expect(screen.getByRole("combobox", { name: "Langue" })).toHaveValue("fr");
    expect(window.localStorage.getItem("panoptic.language")).toBe("fr");
    expect(document.documentElement).toHaveAttribute("lang", "fr");
  });
});
