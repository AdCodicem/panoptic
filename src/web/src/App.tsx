import "@mantine/core/styles.css";

import { MantineProvider } from "@mantine/core";
import type { i18n } from "i18next";
import { useEffect } from "react";
import { I18nextProvider } from "react-i18next";

import { AboutView } from "./features/about/AboutView";
import { AppLayout } from "./layout/AppLayout";
import { theme } from "./theme";

export default function App({ i18n }: { i18n: i18n }) {
  // Assistive technologies read the page in the language <html> declares.
  useEffect(() => {
    const apply = (language: string) => {
      document.documentElement.lang = language;
    };
    apply(i18n.language);
    i18n.on("languageChanged", apply);
    return () => {
      i18n.off("languageChanged", apply);
    };
  }, [i18n]);

  return (
    <I18nextProvider i18n={i18n}>
      <MantineProvider theme={theme} defaultColorScheme="auto">
        <AppLayout>
          <AboutView />
        </AppLayout>
      </MantineProvider>
    </I18nextProvider>
  );
}
