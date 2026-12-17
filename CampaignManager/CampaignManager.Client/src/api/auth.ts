/** Calls to CampaignManager.API's AuthController (api/auth). Mirrors LoginDto / RegisterDto / CurrentUserDto. */
import { request } from './client';

export { ApiError } from './client';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  userName: string;
  email: string;
  displayName: string;
  password: string;
  confirmPassword: string;
}

export interface CurrentUser {
  id: string;
  userName: string;
  displayName: string;
  profilePictureUrl: string | null;
  roles: string[];
  /** ISO date while the 30-day deletion grace period runs, otherwise null. */
  deletionRequestedAt: string | null;
}

export function login(body: LoginRequest): Promise<void> {
  return request('/api/auth/login', { method: 'POST', body });
}

export function register(body: RegisterRequest): Promise<void> {
  return request('/api/auth/register', { method: 'POST', body });
}

export function logout(): Promise<void> {
  return request('/api/auth/logout', { method: 'POST' });
}

export function getCurrentUser(signal?: AbortSignal): Promise<CurrentUser> {
  return request<CurrentUser>('/api/auth/me', { signal });
}
