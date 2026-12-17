/** Calls to CampaignsController (api/campaigns). Mirrors CampaignSummaryDto / MyCampaignSummaryDto / PagedResult. */
import { request } from './client';
import type { CampaignTag } from './tags';

export type CampaignStatus = 'Recruiting' | 'Active' | 'Completed';
export type MemberRole = 'Player' | 'GM';

export interface CampaignSummary {
  id: string;
  name: string;
  description: string | null;
  status: CampaignStatus;
  isPublic: boolean;
  maxPlayers: number;
  /** Active members, GM included. */
  playerCount: number;
  creatorDisplayName: string | null;
  createdAt: string;
  tags: CampaignTag[];
}

export interface MyCampaignSummary extends CampaignSummary {
  myRole: MemberRole;
  myCharacterName: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface BrowseCampaignsQuery {
  search?: string;
  tagId?: string;
  status?: CampaignStatus;
  page: number;
  pageSize: number;
}

export function browseCampaigns(query: BrowseCampaignsQuery, signal?: AbortSignal): Promise<PagedResult<CampaignSummary>> {
  return request<PagedResult<CampaignSummary>>('/api/campaigns', { query: { ...query }, signal });
}

export function getMyCampaigns(signal?: AbortSignal): Promise<MyCampaignSummary[]> {
  return request<MyCampaignSummary[]>('/api/campaigns/mine', { signal });
}
