import { createInstance, type i18n } from "i18next";
import { initReactI18next } from "react-i18next";

import { en } from "./en";
import { fr } from "./fr";
import { fallbackLanguage, type Language } from "./languages";

export const resources = {
  en: { translation: en },
  fr: { translation: fr },
} satisfies Record<Language, { translation: typeof en }>;

/**
 * Creates the translation layer. Every visible string goes through it. A key
 * missing from one catalog is a type error (fr.ts must satisfy the English
 * catalog) and fails i18n.test.ts; at run time it would fall back to English,
 * and only a key that no catalog has throws.
 */
export function createI18n(language: Language): i18n {
  const instance = createInstance();
  void instance.use(initReactI18next).init({
    resources,
    lng: language,
    fallbackLng: fallbackLanguage,
    interpolation: { escapeValue: false }, // React escapes
    initAsync: false,
    saveMissing: true,
    missingKeyHandler: (languages, _namespace, key) => {
      throw new Error(
        `Missing translation "${key}" for ${languages.join(", ")}`,
      );
    },
  });
  return instance;
}
