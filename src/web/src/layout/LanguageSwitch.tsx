import { NativeSelect } from "@mantine/core";
import { useTranslation } from "react-i18next";

import { isLanguage, languages, rememberLanguage } from "../i18n/languages";

export function LanguageSwitch() {
  const { t, i18n } = useTranslation();

  return (
    <NativeSelect
      aria-label={t("language.label")}
      size="sm"
      value={i18n.resolvedLanguage}
      data={languages.map((language) => ({
        value: language,
        label: t(`language.${language}`),
      }))}
      onChange={(event) => {
        const language = event.currentTarget.value;
        if (isLanguage(language)) {
          rememberLanguage(language);
          void i18n.changeLanguage(language);
        }
      }}
    />
  );
}
