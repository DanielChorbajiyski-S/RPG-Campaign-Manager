import { useEffect, useRef, type CSSProperties, type ReactNode } from 'react';
import { ACCENT, ACCENT_DIM, LINE, MAIN, MAIN_LIGHT, MAIN_LIGHTER, TEXT } from '../../theme/palette';
import { areaPath, heightAt, pinePath, ridge, seeded, starfield, type Point } from './scene';
import './Vista.css';

/*
 * A night landscape drawn from the palette alone: stars and a ringed moon, mountain ranges
 * fading into the distance, a tower on a crag with one lit window, and a dotted trail
 * from a campfire up to its door. Depth comes from layering (far = lighter, near = darker,
 * the nearest ground is the page itself), not from extra colours.
 */

const WIDTH = 1600;
const SKY_HEIGHT = 900;
const LAND_HEIGHT = 440;
/** The band variant shows the land from this height down (just above the highest peak). */
const BAND_TOP = 130;

const TOWER: Point = [900, 212];
const CAMPFIRE: Point = [566, 412];

const stars = starfield(7, 170, WIDTH, SKY_HEIGHT);

/* Placed in the open sky between the top bar and the hero preview. */
const constellation: Point[] = [
  [968, 58],
  [1030, 30],
  [1102, 52],
  [1166, 26],
  [1232, 48],
  [1214, 80],
];

const MOON: Point = [812, 96];

const far = ridge({
  seed: 11,
  width: WIDTH,
  base: 236,
  amplitude: 52,
  step: 18,
  crags: [
    { x: 250, y: 150, slope: 0.95 },
    { x: 640, y: 178, slope: 0.9 },
    { x: 1420, y: 168, slope: 0.85 },
  ],
});

const mid = ridge({
  seed: 23,
  width: WIDTH,
  base: 300,
  amplitude: 36,
  step: 24,
  crags: [{ x: TOWER[0], y: TOWER[1], slope: 0.8 }],
});

const near = ridge({
  seed: 5,
  width: WIDTH,
  base: 352,
  amplitude: 26,
  step: 64,
});
const ground = ridge({
  seed: 3,
  width: WIDTH,
  base: 410,
  amplitude: 12,
  step: 90,
});

/** Pines along the near hills, skipping some spots so they gather in groves. */
const nearPines = (() => {
  const random = seeded(41);
  const trees: string[] = [];
  for (let x = -20; x < WIDTH + 20; x += 13 + random() * 16) {
    const grove = Math.sin(x / 180) + Math.sin(x / 67) * 0.5;
    if (grove < 0.15) continue;
    trees.push(pinePath(x, heightAt(near, x) + 4, 16 + random() * 22));
  }
  return trees.join('');
})();

/** A few tall pines in the foreground at the edges, framing the view. */
const framePines = [
  [36, 96],
  [78, 132],
  [118, 84],
  [1482, 90],
  [1528, 140],
  [1572, 104],
]
  .map(([x, h]) => pinePath(x, heightAt(ground, x) + 10, h))
  .join('');

const trail =
  `M${CAMPFIRE[0] + 14} ${CAMPFIRE[1] - 4}` +
  ' C 700 406, 790 384, 716 362' +
  ' S 640 326, 742 302' +
  ' S 856 268, 870 246' +
  ` S ${TOWER[0] - 10} ${TOWER[1] + 14}, ${TOWER[0] - 2} ${TOWER[1] + 2}`;

const waypoints: Point[] = [
  [716, 362],
  [742, 302],
];

const embers = [
  { dx: -3, delay: 0, duration: 3.4 },
  { dx: 2, delay: 0.9, duration: 4.1 },
  { dx: 5, delay: 1.7, duration: 3.1 },
  { dx: -1, delay: 2.4, duration: 4.6 },
  { dx: 1, delay: 3.2, duration: 3.7 },
];

/** Sets --vista-scroll on the element to the page's scroll offset, for the parallax layers. */
function useParallax<T extends HTMLElement>() {
  const ref = useRef<T>(null);

  useEffect(() => {
    const element = ref.current;
    if (!element || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    let frame = 0;
    const update = () => {
      frame = 0;
      element.style.setProperty('--vista-scroll', String(Math.min(window.scrollY, 1200)));
    };
    const onScroll = () => {
      if (!frame) frame = requestAnimationFrame(update);
    };

    update();
    window.addEventListener('scroll', onScroll, { passive: true });
    return () => {
      window.removeEventListener('scroll', onScroll);
      if (frame) cancelAnimationFrame(frame);
    };
  }, []);

  return ref;
}

/** A layer that drifts at `depth` × scroll speed: 0 stays with the page, higher lags behind. */
function Layer({ depth, children }: { depth: number; children: ReactNode }) {
  return (
    <g className="vista__layer" style={{ '--depth': depth } as CSSProperties}>
      {children}
    </g>
  );
}

function Sky() {
  return (
    <svg
      className="vista__sky"
      viewBox={`0 0 ${WIDTH} ${SKY_HEIGHT}`}
      preserveAspectRatio="xMidYMin slice"
      height={SKY_HEIGHT}
      aria-hidden="true"
    >
      <defs>
        <mask id="vista-crescent">
          <rect x={MOON[0] - 90} y={MOON[1] - 90} width="180" height="180" fill="white" />
          <circle cx={MOON[0] + 14} cy={MOON[1] - 14} r="31" fill="black" />
        </mask>
      </defs>

      <Layer depth={0.35}>
        {stars.map((star, i) => (
          <circle
            key={i}
            className={star.twinkle ? 'vista__twinkle' : undefined}
            cx={star.x}
            cy={star.y}
            r={star.r}
            fill={TEXT}
            opacity={star.opacity}
            style={star.twinkle ? { animationDelay: `${star.delay}s` } : undefined}
          />
        ))}

        <g className="vista__constellation">
          <polyline
            points={constellation.map((p) => p.join(',')).join(' ')}
            fill="none"
            stroke={ACCENT_DIM}
            strokeWidth="0.8"
            strokeOpacity="0.55"
          />
          {constellation.map(([x, y]) => (
            <circle key={`${x}-${y}`} cx={x} cy={y} r="2.1" fill={TEXT} />
          ))}
        </g>

        {/* Crescent moon inside the brand's double ring, like an astrolabe. */}
        <g className="vista__moon">
          <circle cx={MOON[0]} cy={MOON[1]} r="34" fill={TEXT} opacity="0.88" mask="url(#vista-crescent)" />
          <circle cx={MOON[0]} cy={MOON[1]} r="54" fill="none" stroke={ACCENT_DIM} strokeOpacity="0.5" />
          <circle
            cx={MOON[0]}
            cy={MOON[1]}
            r="63"
            fill="none"
            stroke={ACCENT_DIM}
            strokeOpacity="0.35"
            strokeDasharray="1 6"
            strokeLinecap="round"
          />
        </g>
      </Layer>
    </svg>
  );
}

function Land({ band }: { band: boolean }) {
  return (
    <svg
      className="vista__land"
      // The band is a short, wide strip: there the ranges are stretched flat instead of cropped,
      // so their peaks survive (distant mountains look right flattened; the tower would not).
      viewBox={band ? `0 ${BAND_TOP} ${WIDTH} ${LAND_HEIGHT - BAND_TOP}` : `0 0 ${WIDTH} ${LAND_HEIGHT}`}
      preserveAspectRatio={band ? 'none' : 'xMidYMax slice'}
      aria-hidden="true"
    >
      <defs>
        <linearGradient id="vista-mist" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor={MAIN_LIGHT} stopOpacity="0" />
          <stop offset="1" stopColor={MAIN_LIGHT} stopOpacity="0.85" />
        </linearGradient>
      </defs>

      <Layer depth={0.22}>
        <path d={areaPath(far, LAND_HEIGHT)} fill={LINE} />
      </Layer>

      <Layer depth={0.14}>
        <path d={areaPath(mid, LAND_HEIGHT)} fill={MAIN_LIGHTER} />
        {!band && <Tower />}
        <rect x="-40" y="262" width={WIDTH + 80} height="110" fill="url(#vista-mist)" />
      </Layer>

      {!band && (
        <>
          <Layer depth={0.07}>
            <path d={areaPath(near, LAND_HEIGHT)} fill={MAIN_LIGHT} />
            <path d={nearPines} fill={MAIN} />
          </Layer>

          <Layer depth={0}>
            <path d={areaPath(ground, LAND_HEIGHT)} fill={MAIN} />
            <path d={framePines} fill={MAIN} />

            <path
              d={trail}
              fill="none"
              stroke={ACCENT}
              strokeOpacity="0.75"
              strokeWidth="2"
              strokeDasharray="0.5 9"
              strokeLinecap="round"
            />
            {waypoints.map(([x, y]) => (
              <rect
                key={x}
                x={x - 3.5}
                y={y - 3.5}
                width="7"
                height="7"
                fill={MAIN}
                stroke={ACCENT}
                strokeWidth="1.2"
                transform={`rotate(45 ${x} ${y})`}
              />
            ))}

            <Campfire />
          </Layer>
        </>
      )}
    </svg>
  );
}

function Tower() {
  const [x, y] = TOWER;
  return (
    <g>
      {/* Keep: slightly tapering body and a pointed roof. */}
      <path d={`M${x - 12} ${y + 6}L${x - 10} ${y - 64}L${x + 10} ${y - 64}L${x + 12} ${y + 6}Z`} fill={MAIN_LIGHTER} />
      <path d={`M${x - 15} ${y - 62}L${x} ${y - 100}L${x + 15} ${y - 62}Z`} fill={MAIN_LIGHTER} />
      {/* Side turret. */}
      <path d={`M${x + 9} ${y + 6}L${x + 10} ${y - 34}L${x + 22} ${y - 34}L${x + 23} ${y + 6}Z`} fill={MAIN_LIGHTER} />
      <path d={`M${x + 8} ${y - 33}L${x + 16} ${y - 52}L${x + 24} ${y - 33}Z`} fill={MAIN_LIGHTER} />
      {/* Pennant. */}
      <path d={`M${x} ${y - 100}L${x} ${y - 116}`} stroke={MAIN_LIGHTER} strokeWidth="1.5" />
      <path d={`M${x} ${y - 116}L${x + 11} ${y - 112}L${x} ${y - 108}Z`} fill={ACCENT_DIM} />
      {/* Someone is still awake up there. */}
      <rect className="vista__window" x={x - 2} y={y - 50} width="4" height="7" rx="2" fill={ACCENT} />
      <rect x={x + 14} y={y - 22} width="3" height="5" rx="1.5" fill={ACCENT_DIM} />
    </g>
  );
}

function Campfire() {
  const [x, y] = CAMPFIRE;
  return (
    <g>
      <path
        d={`M${x - 9} ${y + 2}L${x + 9} ${y - 3}M${x - 9} ${y - 3}L${x + 9} ${y + 2}`}
        stroke={ACCENT_DIM}
        strokeWidth="2.2"
        strokeLinecap="round"
      />
      <path
        className="vista__flame"
        d={`M${x - 6} ${y - 2}C${x - 7} ${y - 10}, ${x - 1} ${y - 12}, ${x} ${y - 20}C${x + 2} ${y - 13}, ${x + 7} ${y - 10}, ${x + 6} ${y - 2}Z`}
        fill={ACCENT}
      />
      {embers.map((ember, i) => (
        <circle
          key={i}
          className="vista__ember"
          cx={x + ember.dx}
          cy={y - 18}
          r="1.3"
          fill={ACCENT}
          style={{
            animationDelay: `${ember.delay}s`,
            animationDuration: `${ember.duration}s`,
          }}
        />
      ))}
    </g>
  );
}

interface VistaProps {
  /** full: the whole scene. band: sky and distant mountains only, for a page header. */
  variant?: 'full' | 'band';
  className?: string;
}

/** Full illustration: sky over the whole box, landscape along its bottom edge. Decorative only. */
export function Vista({ variant = 'full', className }: VistaProps) {
  const ref = useParallax<HTMLDivElement>();
  return (
    <div ref={ref} className={['vista', `vista--${variant}`, className].filter(Boolean).join(' ')} aria-hidden="true">
      <Sky />
      <Land band={variant === 'band'} />
    </div>
  );
}
