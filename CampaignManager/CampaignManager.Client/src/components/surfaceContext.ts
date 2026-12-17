import { createContext, useContext } from 'react';
import { innerRadius } from '../theme/shape';

export interface SurfaceGeometry {
  radius: number;
  padding: number;
  border: number;
}

export const SurfaceContext = createContext<SurfaceGeometry | null>(null);

/**
 * Radius for an element placed directly inside the nearest Surface, flush with its padding.
 * `offset` is any extra gap between the Surface's padding edge and the element.
 * Returns `fallback` when there is no enclosing Surface.
 */
export function useNestedRadius(fallback: number, offset = 0): number {
  const parent = useContext(SurfaceContext);
  return parent ? innerRadius(parent.radius, parent.padding + offset, parent.border) : fallback;
}
