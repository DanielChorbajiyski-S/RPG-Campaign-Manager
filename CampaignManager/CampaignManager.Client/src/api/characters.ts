/** Calls to CharactersController (api/characters). Mirrors CharacterSummaryDto. */
import { request } from './client';

export interface CharacterSummary {
  id: string;
  name: string;
  portraitUrl: string | null;
  archetypeName: string;
  level: number;
}

export function getMyCharacters(signal?: AbortSignal): Promise<CharacterSummary[]> {
  return request<CharacterSummary[]>('/api/characters', { signal });
}

/** Mirrors CharacterCreateDto. */
export interface CharacterCreate {
  name: string;
  archetypeId: string;
}

export const CHARACTER_NAME_MAX = 50;

/** Returns the new character (CharacterDetailsDto); only the id is needed so far. */
export function createCharacter(body: CharacterCreate): Promise<{ id: string; name: string }> {
  return request('/api/characters', { method: 'POST', body });
}

/** Mirrors CharacterStatDto. totalValue = value + equipmentBonus. */
export interface CharacterStat {
  statId: string;
  statName: string;
  value: number;
  equipmentBonus: number;
  totalValue: number;
}

/** Mirrors ItemStatBonusDto. */
export interface ItemStatBonus {
  statId: string;
  statName: string;
  bonusValue: number;
}

/** Mirrors CharacterItemDto. */
export interface CharacterItem {
  itemId: string;
  name: string;
  description: string | null;
  isEquipped: boolean;
  acquiredAt: string;
  bonuses: ItemStatBonus[];
}

/** Mirrors CharacterDetailsDto. Any player may read a character; only its owner may change it. */
export interface CharacterDetails {
  id: string;
  userId: string;
  name: string;
  portraitUrl: string | null;
  archetypeId: string;
  archetypeName: string;
  level: number;
  experiencePoints: number;
  availableStatPoints: number;
  createdAt: string;
  stats: CharacterStat[];
  items: CharacterItem[];
}

export function getCharacter(id: string, signal?: AbortSignal): Promise<CharacterDetails> {
  return request<CharacterDetails>(`/api/characters/${encodeURIComponent(id)}`, { signal });
}

export function renameCharacter(id: string, name: string): Promise<void> {
  return request(`/api/characters/${encodeURIComponent(id)}`, { method: 'PUT', body: { name } });
}

export function uploadPortrait(id: string, file: File): Promise<{ portraitUrl: string }> {
  const body = new FormData();
  body.append('file', file);
  return request(`/api/characters/${encodeURIComponent(id)}/portrait`, { method: 'PUT', body });
}

export function removePortrait(id: string): Promise<void> {
  return request(`/api/characters/${encodeURIComponent(id)}/portrait`, { method: 'DELETE' });
}

/** Mirrors AllocateStatPointsDto: each stat once, every entry at least 1 point. */
export function allocateStatPoints(id: string, allocations: { statId: string; points: number }[]): Promise<void> {
  return request(`/api/characters/${encodeURIComponent(id)}/stat-points`, {
    method: 'POST',
    body: { allocations },
  });
}

export function setItemEquipped(id: string, itemId: string, equipped: boolean): Promise<void> {
  const action = equipped ? 'equip' : 'unequip';
  return request(`/api/characters/${encodeURIComponent(id)}/items/${encodeURIComponent(itemId)}/${action}`, {
    method: 'POST',
  });
}

export function deleteCharacter(id: string): Promise<void> {
  return request(`/api/characters/${encodeURIComponent(id)}`, { method: 'DELETE' });
}
