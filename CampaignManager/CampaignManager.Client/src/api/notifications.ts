/** Calls to NotificationsController (api/notifications). Mirrors NotificationDto. */
import { request } from './client';

export interface Notification {
  id: string;
  message: string;
  isRead: boolean;
  createdAt: string;
}

export function getNotifications(signal?: AbortSignal): Promise<Notification[]> {
  return request<Notification[]>('/api/notifications', { signal });
}

export async function getUnreadCount(signal?: AbortSignal): Promise<number> {
  const { count } = await request<{ count: number }>('/api/notifications/unread-count', { signal });
  return count;
}

export function markAllAsRead(): Promise<void> {
  return request('/api/notifications/read-all', { method: 'POST' });
}
