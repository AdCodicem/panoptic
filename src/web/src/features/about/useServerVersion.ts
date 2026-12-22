import { useEffect, useState } from "react";

import { getServerVersion } from "../../api/client";

/** The server's version, or `undefined` while it is unknown or unreachable. */
export function useServerVersion(): string | undefined {
  const [version, setVersion] = useState<string>();

  useEffect(() => {
    const controller = new AbortController();
    getServerVersion(controller.signal).then(
      (response) => {
        setVersion(response.version);
      },
      () => {
        // The view says the version is not available: nothing else to do.
      },
    );
    return () => {
      controller.abort();
    };
  }, []);

  return version;
}
