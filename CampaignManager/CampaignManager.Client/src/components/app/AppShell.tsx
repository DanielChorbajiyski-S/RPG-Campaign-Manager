import { useState } from 'react';
import { Link, NavLink, Outlet, useNavigate } from 'react-router';
import { HOME_PATH, PROFILE_PATH, isPlayer, useSession } from '../../session/sessionContext';
import { Initial } from '../Initial';
import { Sigil } from '../Sigil';
import { Vista } from '../vista/Vista';
import { NotificationsMenu } from './NotificationsMenu';
import '../TopBar.css'; // .brand
import './AppShell.css';

const links = [
  { to: HOME_PATH, label: 'Your campaigns', end: true },
  { to: '/campaigns/browse', label: 'Find a campaign', end: false },
  { to: '/characters', label: 'Characters', end: false },
];

/**
 * Frame for every signed-in page: navigation bar on top, the page below.
 * Who may see which page is decided by the route guards (RequirePlayer, RequireActiveAccount).
 */
export function AppShell() {
  const { session, logout } = useSession();
  const navigate = useNavigate();
  const [leaving, setLeaving] = useState(false);

  // RequireSession only renders this for a signed-in user.
  if (session.status !== 'signedIn') return null;
  const { user } = session;
  const active = user.deletionRequestedAt === null;
  const canPlay = active && isPlayer(user);

  async function handleLogout() {
    setLeaving(true);
    await logout();
    navigate('/', { replace: true });
  }

  const accountMark = (
    <>
      <Initial name={user.displayName} imageUrl={user.profilePictureUrl} size={32} />
      <span className="account__name">{user.displayName}</span>
    </>
  );

  return (
    <div className="app">
      <header className="appbar">
        <div className="appbar__inner page-width">
          <Link className="brand" to={canPlay ? HOME_PATH : PROFILE_PATH}>
            <Sigil size={28} className="brand__mark" />
            <span className="brand__name">Campaign Manager</span>
          </Link>

          {canPlay && (
            <nav className="appnav" aria-label="Main">
              {links.map((link) => (
                <NavLink
                  key={link.to}
                  to={link.to}
                  end={link.end}
                  className={({ isActive }) => (isActive ? 'appnav__link appnav__link--active' : 'appnav__link')}
                >
                  {link.label}
                </NavLink>
              ))}
            </nav>
          )}

          <div className="appbar__actions">
            {canPlay && <NotificationsMenu />}

            {active ? (
              <NavLink
                to={PROFILE_PATH}
                className={({ isActive }) => (isActive ? 'account account--link account--active' : 'account account--link')}
                aria-label={`Your profile (${user.displayName})`}
              >
                {accountMark}
              </NavLink>
            ) : (
              <span className="account">{accountMark}</span>
            )}

            <button type="button" className="link appbar__logout" onClick={handleLogout} disabled={leaving}>
              {leaving ? 'Logging out…' : 'Log out'}
            </button>
          </div>
        </div>
      </header>

      <main className="app__main page-width">
        <Vista variant="band" className="app__vista" />
        <Outlet />
      </main>
    </div>
  );
}
