import { createContext, useContext } from 'react';
import type { CurrentUser } from '../api/auth';

export type Session =
  | { status: 'loading' }
  | { status: 'signedOut' }
  | { status: 'signedIn'; user: CurrentUser };

export interface SessionApi {
  session: Session;
  /** Asks the API who is signed in (call after logging in or registering). */
  refresh: () => Promise<void>;
  logout: () => Promise<void>;
}

/** Where a signed-in player lands. */
export const HOME_PATH = '/campaigns';

/** The signed-in user's own profile and account settings. */
export const PROFILE_PATH = '/profile';

export const SessionContext = createContext<SessionApi | null>(null);

export function useSession(): SessionApi {
  const value = useContext(SessionContext);
  if (!value) throw new Error('useSession must be used inside <SessionProvider>.');
  return value;
}

/** Players have the User role. Admin accounts manage game data and do not play. */
export function isPlayer(user: CurrentUser): boolean {
  return user.roles.includes('User');
}
