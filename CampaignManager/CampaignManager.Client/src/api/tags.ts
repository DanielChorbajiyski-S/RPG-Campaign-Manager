/** Calls to TagsController (api/tags). Mirrors CampaignTagDto. */
import { request } from './client';

export interface CampaignTag {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
}

export function getTags(signal?: AbortSignal): Promise<CampaignTag[]> {
  return request<CampaignTag[]>('/api/tags', { signal });
}
