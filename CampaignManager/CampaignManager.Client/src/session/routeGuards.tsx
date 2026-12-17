import type { ReactNode } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router';
import { AdminNotice, DeletionNotice } from '../components/app/AccountNotice';
import { HOME_PATH, isPlayer, useSession } from './sessionContext';

/** Pages behind login. Signed-out visitors go to /login and come back afterwards. */
export function RequireSession() {
  const { session } = useSession();
  const location = useLocation();

  if (session.status === 'loading') return null;
  if (session.status === 'signedOut') {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />;
  }

  return <Outlet />;
}

/**
 * The user's own account pages (profile). Any role, as the API's ActiveAccount policy;
 * an account waiting for deletion sees the deletion notice instead.
 * Used inside RequireSession, so the session is always signed in here.
 */
export function RequireActiveAccount() {
  const { session } = useSession();
  if (session.status !== 'signedIn') return null;

  const { deletionRequestedAt } = session.user;
  return deletionRequestedAt ? <DeletionNotice requestedAt={deletionRequestedAt} /> : <Outlet />;
}

/** Game pages, as the API's Player policy: role User and no deletion pending. Admins see a notice. */
export function RequirePlayer() {
  const { session } = useSession();
  if (session.status !== 'signedIn') return null;

  const { user } = session;
  if (user.deletionRequestedAt) return <DeletionNotice requestedAt={user.deletionRequestedAt} />;
  if (!isPlayer(user)) return <AdminNotice />;
  return <Outlet />;
}

/**
 * Landing, login and register: a signed-in user is sent on, back to the page that asked them
 * to log in (RequireSession put it in the location state) or to their home page.
 */
export function SignedOutOnly({ children }: { children: ReactNode }) {
  const { session } = useSession();
  const location = useLocation();

  if (session.status === 'signedIn') {
    const from = (location.state as { from?: string } | null)?.from;
    return <Navigate to={from ?? HOME_PATH} replace />;
  }

  return children;
}
