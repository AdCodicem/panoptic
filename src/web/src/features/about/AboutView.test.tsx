import { MantineProvider } from "@mantine/core";
import { render, screen } from "@testing-library/react";
import { I18nextProvider } from "react-i18next";
import { describe, expect, it } from "vitest";

import { createI18n } from "../../i18n";
import { AboutView } from "./AboutView";

describe("AboutView", () => {
  it("shows the version it is given", () => {
    render(
      <I18nextProvider i18n={createI18n("en")}>
        <MantineProvider>
          <AboutView version="0.1.0" />
        </MantineProvider>
      </I18nextProvider>,
    );

    expect(screen.getByText("0.1.0")).toBeVisible();
    expect(screen.queryByText("Not available")).not.toBeInTheDocument();
  });
});
