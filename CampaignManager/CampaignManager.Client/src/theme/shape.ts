/** Corner radii and spacing, in px. */
export const RADIUS = {
  sm: 8,
  md: 14,
  lg: 28,
} as const;

export const BORDER_WIDTH = 1;

/** Exposes the radii to CSS as --radius-sm / --radius-md / --radius-lg. */
export function applyShape(root: HTMLElement = document.documentElement): void {
  for (const [key, value] of Object.entries(RADIUS)) {
    root.style.setProperty(`--radius-${key}`, `${value}px`);
  }
  root.style.setProperty('--border-width', `${BORDER_WIDTH}px`);
}

/**
 * Radius for an element sitting inside another one, so both corners
 * share the same centre and the gap between them stays even.
 *
 *   inner = outer - (border of the parent) - (distance from the parent's
 *           inner edge to the child, normally the parent's padding)
 *
 * Using the same radius on both elements makes the inner corner look
 * too round, because the padding pushes it inward. Never below 0.
 */
export function innerRadius(outerRadius: number, inset: number, parentBorder = BORDER_WIDTH): number {
  return Math.max(0, outerRadius - parentBorder - inset);
}
