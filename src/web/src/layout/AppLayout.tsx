import { AppShell, Burger, Group, NavLink, Text } from "@mantine/core";
import { useDisclosure } from "@mantine/hooks";
import type { ReactNode } from "react";
import { useTranslation } from "react-i18next";

import classes from "./AppLayout.module.css";
import { LanguageSwitch } from "./LanguageSwitch";

const mainId = "main-content";

/** The application shell: header, navigation, and the current view. */
export function AppLayout({ children }: { children: ReactNode }) {
  const { t } = useTranslation();
  const [opened, { toggle }] = useDisclosure(false);

  return (
    <AppShell
      header={{ height: 56 }}
      navbar={{ width: 240, breakpoint: "sm", collapsed: { mobile: !opened } }}
      padding="xl"
    >
      <a className={classes.skipLink} href={`#${mainId}`}>
        {t("app.skipToContent")}
      </a>
      <AppShell.Header className={classes.header}>
        <Group h="100%" px="md" justify="space-between" wrap="nowrap">
          <Group gap="sm" wrap="nowrap">
            <Burger
              opened={opened}
              onClick={toggle}
              hiddenFrom="sm"
              size="sm"
              color="white"
              aria-label={t(opened ? "navigation.close" : "navigation.open")}
              aria-expanded={opened}
            />
            <Text className={classes.wordmark} fw={650} size="lg">
              {t("app.name")}
            </Text>
          </Group>
          <LanguageSwitch />
        </Group>
      </AppShell.Header>
      <AppShell.Navbar
        p="sm"
        component="nav"
        aria-label={t("navigation.label")}
      >
        <NavLink
          href="#about"
          label={t("navigation.about")}
          active
          aria-current="page"
        />
      </AppShell.Navbar>
      <AppShell.Main id={mainId} tabIndex={-1}>
        {children}
      </AppShell.Main>
    </AppShell>
  );
}
