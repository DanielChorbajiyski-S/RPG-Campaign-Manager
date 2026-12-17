/** Calls to CampaignManager.API's AccountController (api/account): the signed-in user's own account. */
import { request } from './client';

/** Mirrors UserProfileDto. */
export interface UserProfile {
  id: string;
  userName: string;
  email: string;
  displayName: string;
  profilePictureUrl: string | null;
  bio: string | null;
  createdAt: string;
  deletionRequestedAt: string | null;
}

/** Mirrors UpdateProfileDto. */
export interface ProfileUpdate {
  displayName: string;
  bio: string | null;
}

/** Mirrors ChangePasswordDto. */
export interface PasswordChange {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

/** Same limits as the API's PhotoService, so most bad files are caught before uploading. */
export const PICTURE_MAX_BYTES = 5 * 1024 * 1024;
export const PICTURE_TYPES = ['image/jpeg', 'image/png', 'image/webp'];

/** Mirrors the DbConstraints the API validates against. */
export const DISPLAY_NAME_MAX = 50;
export const BIO_MAX = 500;

export function getProfile(signal?: AbortSignal): Promise<UserProfile> {
  return request<UserProfile>('/api/account/profile', { signal });
}

export function updateProfile(body: ProfileUpdate): Promise<UserProfile> {
  return request<UserProfile>('/api/account/profile', { method: 'PUT', body });
}

export function uploadProfilePicture(file: File): Promise<{ profilePictureUrl: string }> {
  const body = new FormData();
  body.append('file', file);
  return request('/api/account/profile/picture', { method: 'PUT', body });
}

export function removeProfilePicture(): Promise<void> {
  return request('/api/account/profile/picture', { method: 'DELETE' });
}

export function changePassword(body: PasswordChange): Promise<void> {
  return request('/api/account/password', { method: 'POST', body });
}
