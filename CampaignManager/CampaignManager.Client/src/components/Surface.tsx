import type { CSSProperties, ReactNode } from 'react';
import { BORDER_WIDTH, RADIUS } from '../theme/shape';
import { SurfaceContext, useNestedRadius } from './surfaceContext';

interface SurfaceProps {
  /** Padding in px. Elements nested inside use it to calculate their radius. */
  padding: number;
  /** Only used by the outermost Surface. A nested Surface calculates its radius from its parent. */
  radius?: number;
  /** raised = MAIN_LIGHT, sunken = MAIN, inset = MAIN_LIGHTER. */
  tone?: 'raised' | 'sunken' | 'inset';
  bordered?: boolean;
  /** Extra distance from the parent's padding edge, if this Surface is not flush with it. */
  offset?: number;
  className?: string;
  style?: CSSProperties;
  children?: ReactNode;
}

/**
 * A panel that knows how deep it is. Put a Surface inside a Surface and the inner one's
 * radius is calculated as outer radius - parent border - parent padding, so the corners
 * stay concentric at any depth.
 */
export function Surface({
  padding,
  radius = RADIUS.lg,
  tone = 'raised',
  bordered = true,
  offset = 0,
  className,
  style,
  children,
}: SurfaceProps) {
  const resolvedRadius = useNestedRadius(radius, offset);
  const border = bordered ? BORDER_WIDTH : 0;

  const classes = ['surface', `surface--${tone}`, bordered && 'surface--bordered', className]
    .filter(Boolean)
    .join(' ');

  return (
    <SurfaceContext.Provider value={{ radius: resolvedRadius, padding, border }}>
      <div className={classes} style={{ borderRadius: resolvedRadius, padding, ...style }}>
        {children}
      </div>
    </SurfaceContext.Provider>
  );
}
