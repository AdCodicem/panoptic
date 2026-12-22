import { StrictMode } from "react";
import { createRoot } from "react-dom/client";

import App from "./App";
import { createI18n } from "./i18n";
import { detectLanguage } from "./i18n/languages";

const root = document.getElementById("root");
if (!root) {
  throw new Error("The page has no #root element.");
}

createRoot(root).render(
  <StrictMode>
    <App i18n={createI18n(detectLanguage())} />
  </StrictMode>,
);
