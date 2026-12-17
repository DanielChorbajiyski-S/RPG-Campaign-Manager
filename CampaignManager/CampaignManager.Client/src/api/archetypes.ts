/** Calls to ArchetypesController (api/archetypes). Mirrors ArchetypeDto. */
import { request } from './client';

export interface ArchetypeBaseStat {
  statId: string;
  statName: string;
  baseValue: number;
}

export interface Archetype {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  baseStats: ArchetypeBaseStat[];
}

/** Active archetypes only: the ones a new character can be. */
export function getArchetypes(signal?: AbortSignal): Promise<Archetype[]> {
  return request<Archetype[]>('/api/archetypes', { signal });
}
