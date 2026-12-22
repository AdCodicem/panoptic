import { Anchor, Stack, Text, Title } from "@mantine/core";
import { useTranslation } from "react-i18next";

import classes from "./AboutView.module.css";

const sourceUrl = "https://github.com/AdCodicem/panoptic";

/** What this instance is: its version, its license, where its source lives. */
export function AboutView({ version }: { version?: string | undefined }) {
  const { t } = useTranslation();

  return (
    <Stack gap="lg" maw="42rem">
      <Title order={1}>{t("about.title")}</Title>
      <Text>{t("about.summary")}</Text>
      <dl className={classes.facts}>
        <dt>{t("about.version")}</dt>
        <dd>{version ?? t("about.versionUnknown")}</dd>
        <dt>{t("about.license")}</dt>
        <dd>{t("about.licenseName")}</dd>
        <dt>{t("about.source")}</dt>
        <dd>
          <Anchor href={sourceUrl} underline="always">
            {t("about.sourceLink")}
          </Anchor>
        </dd>
      </dl>
    </Stack>
  );
}
