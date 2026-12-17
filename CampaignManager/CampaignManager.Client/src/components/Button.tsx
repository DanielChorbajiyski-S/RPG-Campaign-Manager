import type { ButtonHTMLAttributes } from 'react';
import { RADIUS } from '../theme/shape';
import { useNestedRadius } from './surfaceContext';

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'accent' | 'ghost' | 'danger';
  size?: 'sm' | 'md' | 'lg';
  /** Set when the button sits flush in a Surface's corner: its radius is then calculated from the Surface. */
  nested?: boolean;
}

export function Button({ variant = 'accent', size = 'md', nested = false, className, style, ...rest }: ButtonProps) {
  const nestedRadius = useNestedRadius(RADIUS.sm);
  const classes = ['button', `button--${variant}`, size !== 'md' && `button--${size}`, className]
    .filter(Boolean)
    .join(' ');

  return (
    <button
      type="button"
      className={classes}
      style={nested ? { borderRadius: nestedRadius, ...style } : style}
      {...rest}
    />
  );
}
