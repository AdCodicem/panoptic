import { describe, expect, it } from "vitest";

import { createI18n, resources } from ".";
import { detectLanguage, languages, rememberLanguage } from "./languages";

function keysOf(value: object, prefix = ""): string[] {
  return Object.entries(value).flatMap(([key, child]) =>
    typeof child === "object" && child !== null
      ? keysOf(child as object, `${prefix}${key}.`)
      : [`${prefix}${key}`],
  );
}

describe("catalogs", () => {
  it.each(languages)("%s has exactly the keys of the reference", (language) => {
    expect(keysOf(resources[language].translation).sort()).toEqual(
      keysOf(resources.en.translation).sort(),
    );
  });

  it.each(languages)("%s has no empty string", (language) => {
    const instance = createI18n(language);
    for (const key of keysOf(resources.en.translation)) {
      expect(instance.t(key as never), key).not.toBe("");
    }
  });

  it("throws on a key no catalog has", () => {
    const instance = createI18n("fr");

    // @ts-expect-error -- the key is in no catalog: the compiler refuses it too
    expect(() => instance.t("about.missing")).toThrow(
      /Missing translation "about.missing"/,
    );
  });
});

describe("detectLanguage", () => {
  const empty = { getItem: () => null };

  it("prefers the remembered language", () => {
    rememberLanguage("fr");

    expect(detectLanguage(window.localStorage, ["en-US"])).toBe("fr");
  });

  it("takes the browser's first supported language", () => {
    expect(detectLanguage(empty, ["de-DE", "fr-CA", "en"])).toBe("fr");
  });

  it("falls back to English", () => {
    expect(detectLanguage(empty, ["de-DE"])).toBe("en");
  });

  it("ignores a remembered value that is not a language", () => {
    expect(detectLanguage({ getItem: () => "xx" }, ["fr"])).toBe("fr");
  });
});
