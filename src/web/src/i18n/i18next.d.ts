import type { Catalog } from "./en";

// Makes `t("unknown.key")` a type error.
declare module "i18next" {
  interface CustomTypeOptions {
    defaultNS: "translation";
    resources: { translation: Catalog };
  }
}
