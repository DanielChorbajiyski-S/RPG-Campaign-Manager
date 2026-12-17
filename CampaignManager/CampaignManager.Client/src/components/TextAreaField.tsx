import { useId, type TextareaHTMLAttributes } from 'react';

interface TextAreaFieldProps extends Omit<TextareaHTMLAttributes<HTMLTextAreaElement>, 'id' | 'value'> {
  label: string;
  value: string;
  hint?: string;
  /** Shows "used / max" under the field; turns brass in the last 10%. */
  maxLength?: number;
}

/** Multi-line twin of TextField. */
export function TextAreaField({ label, hint, maxLength, value, className, ...textarea }: TextAreaFieldProps) {
  const id = useId();
  const hintId = hint ? `${id}-hint` : undefined;
  const near = maxLength !== undefined && value.length >= maxLength * 0.9;

  return (
    <div className={['field', className].filter(Boolean).join(' ')}>
      <label className="field__label" htmlFor={id}>
        {label}
      </label>
      <textarea
        id={id}
        className="field__input"
        aria-describedby={hintId}
        maxLength={maxLength}
        value={value}
        {...textarea}
      />
      {(hint || maxLength !== undefined) && (
        <div className="field__foot">
          {hint && (
            <p id={hintId} className="field__hint">
              {hint}
            </p>
          )}
          {maxLength !== undefined && (
            <span className={near ? 'field__count field__count--near' : 'field__count'} aria-hidden="true">
              {value.length} / {maxLength}
            </span>
          )}
        </div>
      )}
    </div>
  );
}
