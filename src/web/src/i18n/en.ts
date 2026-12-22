// The reference catalog: its keys are the type every other language must
// satisfy (src/i18n/fr.ts) and the keys `t()` accepts (src/i18n/i18next.d.ts).
export const en = {
  app: {
    name: "Panoptic",
    skipToContent: "Skip to content",
  },
  navigation: {
    label: "Main navigation",
    open: "Open navigation",
    close: "Close navigation",
    about: "About",
  },
  language: {
    label: "Language",
    en: "English",
    fr: "Français",
  },
  about: {
    title: "About Panoptic",
    summary:
      "Panoptic gives an IT department one view of its whole portfolio of software projects: architecture, technologies, licenses, code quality and security.",
    version: "Version",
    versionUnknown: "Not available",
    license: "License",
    licenseName: "Apache License 2.0",
    source: "Source code",
    sourceLink: "AdCodicem/panoptic on GitHub",
  },
};

export type Catalog = typeof en;
