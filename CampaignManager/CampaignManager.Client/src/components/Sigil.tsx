interface SigilProps {
  size?: number;
  className?: string;
  strokeWidth?: number;
}

/** The brand mark: a seven-pointed star inside two rings. Inherits currentColor. */
export function Sigil({ size = 28, className, strokeWidth = 1.5 }: SigilProps) {
  const points = 7;
  const r = 34;
  const star = Array.from({ length: points }, (_, i) => {
    // {7/3} heptagram: connect every third vertex.
    const angle = ((i * 3) / points) * Math.PI * 2 - Math.PI / 2;
    return `${50 + r * Math.cos(angle)},${50 + r * Math.sin(angle)}`;
  }).join(' ');

  return (
    <svg
      className={className}
      width={size}
      height={size}
      viewBox="0 0 100 100"
      fill="none"
      stroke="currentColor"
      strokeWidth={strokeWidth}
      vectorEffect="non-scaling-stroke"
      aria-hidden="true"
    >
      <circle cx="50" cy="50" r="47" />
      <circle cx="50" cy="50" r="40" />
      <polygon points={star} strokeLinejoin="round" />
      <circle cx="50" cy="50" r="5" />
    </svg>
  );
}
