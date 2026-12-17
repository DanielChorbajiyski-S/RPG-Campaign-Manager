import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react';
import { ApiError, getCurrentUser, logout as apiLogout } from '../api/auth';
import { setUnauthorizedHandler } from '../api/client';
import { SessionContext, type Session, type SessionApi } from './sessionContext';

/**
 * Asks the API who is signed in and returns how the session should change.
 * Only a 401 means "signed out": a network error keeps a signed-in user signed in.
 */
async function fetchSession(): Promise<(current: Session) => Session> {
  try {
    const user = await getCurrentUser();
    return () => ({ status: 'signedIn', user });
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) return () => ({ status: 'signedOut' });
    return (current) => (current.status === 'loading' ? { status: 'signedOut' } : current);
  }
}

/** Knows who is signed in. Asks the API once on start, and again after login/register. */
export function SessionProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session>({ status: 'loading' });

  const refresh = useCallback(async () => {
    setSession(await fetchSession());
  }, []);

  const logout = useCallback(async () => {
    try {
      await apiLogout();
    } finally {
      setSession({ status: 'signedOut' });
    }
  }, []);

  useEffect(() => {
    // Any 401 from any request means the cookie is gone: drop to the signed-out state.
    setUnauthorizedHandler(() => setSession({ status: 'signedOut' }));

    let active = true;
    fetchSession().then((change) => {
      if (active) setSession(change);
    });

    return () => {
      active = false;
      setUnauthorizedHandler(null);
    };
  }, []);

  const value = useMemo<SessionApi>(() => ({ session, refresh, logout }), [session, refresh, logout]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}
