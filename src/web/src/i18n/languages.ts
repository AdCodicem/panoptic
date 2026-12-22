export const languages = ["en", "fr"] as const;

export type Language = (typeof languages)[number];

export const fallbackLanguage: Language = "en";

const storageKey = "panoptic.language";

export function isLanguage(value: unknown): value is Language {
  return languages.some((language) => language === value);
}

/** The language chosen earlier, else the browser's first supported one, else English. */
export function detectLanguage(
  storage: Pick<Storage, "getItem"> = window.localStorage,
  preferred: readonly string[] = window.navigator.languages,
): Language {
  const stored = storage.getItem(storageKey);
  if (isLanguage(stored)) {
    return stored;
  }

  for (const tag of preferred) {
    const primary = tag.split("-")[0]?.toLowerCase();
    if (isLanguage(primary)) {
      return primary;
    }
  }

  return fallbackLanguage;
}

export function rememberLanguage(
  language: Language,
  storage: Pick<Storage, "setItem"> = window.localStorage,
): void {
  storage.setItem(storageKey, language);
}
