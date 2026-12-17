/**
 * Geometry for the night-landscape illustration (Vista). Generated once from fixed seeds,
 * so every visit draws the same world.
 */

/** Small seeded random generator (mulberry32): same seed, same numbers. */
export function seeded(seed: number): () => number {
  let s = seed;
  return () => {
    s = (s + 0x6d2b79f5) | 0;
    let t = Math.imul(s ^ (s >>> 15), 1 | s);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

export type Point = [number, number];

/** A peak forced into a ridge: the ridge cannot rise above a cone with this tip and slope. */
interface Crag {
  x: number;
  y: number;
  slope: number;
}

interface RidgeOptions {
  seed: number;
  width: number;
  /** Average height of the ridge line (y grows downwards). */
  base: number;
  /** How far the slow swells rise and fall. */
  amplitude: number;
  /** Distance between points: small = jagged rock, large = soft hills. */
  step: number;
  crags?: Crag[];
}

/** A mountain or hill line from left to right, as points. */
export function ridge({ seed, width, base, amplitude, step, crags = [] }: RidgeOptions): Point[] {
  const random = seeded(seed);
  const phaseA = random() * Math.PI * 2;
  const phaseB = random() * Math.PI * 2;
  const points: Point[] = [];

  for (let x = -40; x <= width + 40; x += step) {
    const swell = 0.6 * Math.sin(x / 260 + phaseA) + 0.4 * Math.sin(x / 97 + phaseB);
    let y = base - amplitude * swell + (random() - 0.5) * amplitude * 0.5;

    for (const crag of crags) {
      // Raise the ground into the crag's cone where the cone is higher than the ridge.
      y = Math.min(y, crag.y + Math.abs(x - crag.x) * crag.slope);
    }

    points.push([x, y]);
  }

  // The step rarely lands exactly on the right edge: close the line there so no layer behind peeks out.
  const [lastX, lastY] = points[points.length - 1];
  if (lastX < width + 40) points.push([width + 40, lastY]);

  return points;
}

/** Closed shape under a ridge line, down to `bottom`. */
export function areaPath(points: Point[], bottom: number): string {
  const [first] = points;
  const last = points[points.length - 1];
  const line = points.map(([x, y]) => `L${x.toFixed(1)} ${y.toFixed(1)}`).join('');
  return `M${first[0]} ${bottom}${line}L${last[0]} ${bottom}Z`;
}

/** Height of a ridge at x, between its two nearest points. */
export function heightAt(points: Point[], x: number): number {
  for (let i = 1; i < points.length; i++) {
    const [x1, y1] = points[i];
    if (x1 >= x) {
      const [x0, y0] = points[i - 1];
      return y0 + ((y1 - y0) * (x - x0)) / (x1 - x0);
    }
  }
  return points[points.length - 1][1];
}

export interface Star {
  x: number;
  y: number;
  r: number;
  opacity: number;
  twinkle: boolean;
  delay: number;
}

export function starfield(seed: number, count: number, width: number, height: number): Star[] {
  const random = seeded(seed);
  return Array.from({ length: count }, () => {
    const size = random();
    return {
      x: random() * width,
      // More stars high in the sky, fewer near the horizon.
      y: Math.pow(random(), 1.6) * height,
      r: 0.5 + size * size * 1.4,
      opacity: 0.25 + random() * 0.6,
      twinkle: random() < 0.12,
      delay: random() * 6,
    };
  });
}

/** A pine tree standing on (x, y): three stacked triangles, narrow at the top. */
export function pinePath(x: number, y: number, height: number): string {
  const w = height * 0.36;
  const tiers = [
    [0, 0.42, 1],
    [0.28, 0.72, 0.78],
    [0.55, 1, 0.52],
  ];
  const trunk = `M${x - w * 0.06} ${y}L${x - w * 0.06} ${y - height * 0.12}L${x + w * 0.06} ${y - height * 0.12}L${x + w * 0.06} ${y}Z`;

  return (
    trunk +
    tiers
      .map(([from, to, spread]) => {
        const bottom = y - height * 0.08 - height * from * 0.9;
        const top = y - height * to;
        const half = (w / 2) * spread;
        return `M${x - half} ${bottom}L${x} ${top}L${x + half} ${bottom}Z`;
      })
      .join('')
  );
}
