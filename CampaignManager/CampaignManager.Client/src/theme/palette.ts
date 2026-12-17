/**
 * The single source of truth for every colour in the client.
 * Components never hard-code a hex value: they read these constants,
 * or the CSS custom properties generated from them (see applyPalette).
 */

/** Main colour: a deep verdigris night, almost black. Page background. */
export const MAIN = '#0E1517';

/** Lighter shade of the main colour, for raised surfaces (cards, panels). */
export const MAIN_LIGHT = '#182326';

/** Accent: tarnished candle-lit brass. Calls to action, highlights, focus rings. */
export const ACCENT = '#C9A25A';

/** Supporting shades derived from the three above. */
export const MAIN_LIGHTER = '#22302F'; // hover / nested surfaces on MAIN_LIGHT
export const LINE = '#2C3B3C'; // hairline borders
export const ACCENT_DIM = '#8C7244'; // accent on hover/pressed, decorative strokes

/** Text colours: aged parchment, so text reads warm against the cold background. */
export const TEXT = '#E7DEC8';
export const TEXT_MUTED = '#9B968A';

/** Errors and destructive actions: dried-blood red, muted to sit with the brass. */
export const DANGER = '#D0705F';

/** Drop shadow under floating panels (menus, popovers): near-black, mostly opaque. */
export const SHADOW = 'rgb(5 8 9 / 0.72)';

export const palette = {
  main: MAIN,
  mainLight: MAIN_LIGHT,
  mainLighter: MAIN_LIGHTER,
  accent: ACCENT,
  accentDim: ACCENT_DIM,
  line: LINE,
  text: TEXT,
  textMuted: TEXT_MUTED,
  danger: DANGER,
  shadow: SHADOW,
} as const;

export type PaletteKey = keyof typeof palette;

/** CSS reads the palette through these variables, e.g. var(--color-accent). */
export function applyPalette(root: HTMLElement = document.documentElement): void {
  for (const [key, value] of Object.entries(palette)) {
    const cssName = key.replace(/[A-Z]/g, (c) => `-${c.toLowerCase()}`);
    root.style.setProperty(`--color-${cssName}`, value);
  }
}
