import { BORDER_WIDTH, RADIUS, innerRadius } from '../theme/shape';

interface Option<T extends string> {
  value: T;
  label: string;
}

interface SegmentedControlProps<T extends string> {
  label: string;
  options: Option<T>[];
  value: T;
  onChange: (value: T) => void;
}

const TRACK_PADDING = 3;

/** A row of mutually exclusive choices. The selected thumb's radius is calculated from the track. */
export function SegmentedControl<T extends string>({ label, options, value, onChange }: SegmentedControlProps<T>) {
  const thumbRadius = innerRadius(RADIUS.sm, TRACK_PADDING, BORDER_WIDTH);

  return (
    <div
      className="segmented"
      role="radiogroup"
      aria-label={label}
      style={{ padding: TRACK_PADDING, borderRadius: RADIUS.sm }}
    >
      {options.map((option) => (
        <button
          key={option.value}
          type="button"
          role="radio"
          aria-checked={option.value === value}
          className={option.value === value ? 'segmented__option segmented__option--on' : 'segmented__option'}
          style={{ borderRadius: thumbRadius }}
          onClick={() => onChange(option.value)}
        >
          {option.label}
        </button>
      ))}
    </div>
  );
}
