import { useCallback, useEffect, useEffectEvent, useState } from 'react';
import { errorMessages } from '../api/client';

interface Settled<T> {
  key: string;
  data?: T;
  errors?: string[];
}

export interface QueryState<T> {
  data: T | undefined;
  errors: string[] | undefined;
  /** True until the request for the current key has finished. */
  loading: boolean;
  reload: () => void;
}

/**
 * Loads data for `key` and reloads whenever the key changes. The previous request is
 * cancelled, so a slow old response can never overwrite a newer one.
 * While a new key loads, `data` still holds the previous result (no flicker between pages).
 */
export function useQuery<T>(key: string, load: (signal: AbortSignal) => Promise<T>): QueryState<T> {
  const [settled, setSettled] = useState<Settled<T> | null>(null);
  const [version, setVersion] = useState(0);
  const runLoad = useEffectEvent(load);

  useEffect(() => {
    const controller = new AbortController();

    runLoad(controller.signal).then(
      (data) => setSettled({ key, data }),
      (error: unknown) => {
        if (!controller.signal.aborted) setSettled({ key, errors: errorMessages(error) });
      },
    );

    return () => controller.abort();
  }, [key, version]);

  const reload = useCallback(() => setVersion((v) => v + 1), []);
  const current = settled?.key === key ? settled : null;

  return {
    data: current?.data ?? settled?.data,
    errors: current?.errors,
    loading: current === null,
    reload,
  };
}
