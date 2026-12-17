import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { Sigil } from './Sigil';
import './TopBar.css';

/** Brand on the left, page-specific actions on the right. */
export function TopBar({ children }: { children?: ReactNode }) {
  return (
    <header className="topbar page-width">
      <Link className="brand" to="/">
        <Sigil size={30} className="brand__mark" />
        <span className="brand__name">Campaign Manager</span>
      </Link>
      {children && <nav className="topbar__actions">{children}</nav>}
    </header>
  );
}
