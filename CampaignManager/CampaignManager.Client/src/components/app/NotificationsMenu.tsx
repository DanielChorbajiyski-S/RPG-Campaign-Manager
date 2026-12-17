import { useEffect, useRef, useState } from 'react';
import { errorMessages } from '../../api/client';
import { getNotifications, getUnreadCount, markAllAsRead, type Notification } from '../../api/notifications';
import { useQuery } from '../../hooks/useQuery';
import { RADIUS } from '../../theme/shape';
import { timeAgo } from '../../utils/format';
import { Button } from '../Button';
import { Surface } from '../Surface';

function BellIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5" aria-hidden="true">
      <path d="M6 16V11a6 6 0 1 1 12 0v5l1.5 2h-15L6 16Z" strokeLinejoin="round" />
      <path d="M10 20.5a2 2 0 0 0 4 0" strokeLinecap="round" />
    </svg>
  );
}

/** Bell with the unread count; opens a panel with the latest notifications. */
export function NotificationsMenu() {
  const [open, setOpen] = useState(false);
  const [list, setList] = useState<Notification[] | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const [marking, setMarking] = useState(false);
  const rootRef = useRef<HTMLDivElement>(null);

  const unread = useQuery('unread-count', getUnreadCount);
  const unreadCount = unread.data ?? 0;

  // Close on a click outside or Escape.
  useEffect(() => {
    if (!open) return;

    function onPointerDown(event: PointerEvent) {
      if (!rootRef.current?.contains(event.target as Node)) setOpen(false);
    }
    function onKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') setOpen(false);
    }

    document.addEventListener('pointerdown', onPointerDown);
    document.addEventListener('keydown', onKeyDown);
    return () => {
      document.removeEventListener('pointerdown', onPointerDown);
      document.removeEventListener('keydown', onKeyDown);
    };
  }, [open]);

  async function toggle() {
    if (open) {
      setOpen(false);
      return;
    }

    setOpen(true);
    setErrors([]);
    try {
      setList(await getNotifications());
    } catch (error) {
      setErrors(errorMessages(error));
    }
  }

  async function handleMarkAll() {
    setMarking(true);
    try {
      await markAllAsRead();
      setList((current) => current?.map((n) => ({ ...n, isRead: true })) ?? null);
      unread.reload();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setMarking(false);
    }
  }

  return (
    <div className="notifications" ref={rootRef}>
      <button
        type="button"
        className="icon-button"
        aria-expanded={open}
        aria-haspopup="dialog"
        aria-label={unreadCount > 0 ? `Notifications, ${unreadCount} unread` : 'Notifications'}
        onClick={toggle}
      >
        <BellIcon />
        {unreadCount > 0 && <span className="icon-button__badge">{unreadCount > 99 ? '99+' : unreadCount}</span>}
      </button>

      {open && (
        <div className="notifications__panel" role="dialog" aria-label="Notifications">
          <Surface padding={8} radius={RADIUS.lg} tone="raised" className="notifications__frame">
            <Surface padding={18} tone="sunken" className="notifications__body">
              <h2 className="notifications__title">Notifications</h2>

              {errors.length > 0 && (
                <div className="form-errors" role="alert">
                  {errors.map((m) => (
                    <p key={m}>{m}</p>
                  ))}
                </div>
              )}

              {list === null && errors.length === 0 && <p className="notifications__empty">Loading…</p>}
              {list?.length === 0 && <p className="notifications__empty">Nothing yet. News about your campaigns shows up here.</p>}

              {list && list.length > 0 && (
                <ul className="notifications__list">
                  {list.map((n) => (
                    <li key={n.id} className={n.isRead ? 'notice' : 'notice notice--unread'}>
                      <span className="notice__marker" aria-hidden="true" />
                      <p className="notice__message">{n.message}</p>
                      <time className="notice__time" dateTime={n.createdAt}>
                        {timeAgo(n.createdAt)}
                      </time>
                    </li>
                  ))}
                </ul>
              )}
            </Surface>

            <Button
              variant="ghost"
              nested
              className="notifications__mark"
              disabled={marking || unreadCount === 0}
              onClick={handleMarkAll}
            >
              {marking ? 'Marking…' : 'Mark all as read'}
            </Button>
          </Surface>
        </div>
      )}
    </div>
  );
}
