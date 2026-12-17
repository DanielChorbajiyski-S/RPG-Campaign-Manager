/** Addresses of the character pages, and what they pass to each other. */

export const CHARACTERS_PATH = '/characters';

export const NEW_CHARACTER_PATH = '/characters/new';

export function characterPath(id: string): string {
  return `${CHARACTERS_PATH}/${encodeURIComponent(id)}`;
}

/** What Your characters shows after one was deleted (passed in the location state). */
export interface CharacterDeletedState {
  deleted: string;
}
