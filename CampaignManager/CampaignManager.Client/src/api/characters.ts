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
