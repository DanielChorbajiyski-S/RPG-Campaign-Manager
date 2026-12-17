import type { FormEvent, ReactNode } from 'react';
import { Button } from '../../components/Button';
import { Sigil } from '../../components/Sigil';
import { Surface } from '../../components/Surface';
import { TopBar } from '../../components/TopBar';
import { RADIUS } from '../../theme/shape';
import './AuthLayout.css';

interface AuthLayoutProps {
  title: ReactNode;
  lede: string;
  submitLabel: string;
  pendingLabel: string;
  pending: boolean;
  errors: string[];
  onSubmit: (event: FormEvent<HTMLFormElement>) => void;
  /** The "switch to the other page" line under the form. */
  footer: ReactNode;
  children: ReactNode;
}

/**
 * Shared frame for Log in and Create an account. Same concentric structure as the
 * landing page preview: outer frame -> sunken panel with the fields -> submit button
 * flush with the frame's bottom corners (its radius is calculated, see Button `nested`).
 */
export function AuthLayout({
  title,
  lede,
  submitLabel,
  pendingLabel,
  pending,
  errors,
  onSubmit,
  footer,
  children,
}: AuthLayoutProps) {
  return (
    <div className="auth">
      <TopBar />

      <main className="auth__main page-width">
        <Sigil size={760} strokeWidth={0.4} className="auth__backdrop" />

        <div className="auth__column">
          <h1 className="auth__title">{title}</h1>
          <p className="auth__lede">{lede}</p>

          <form className="auth__form" onSubmit={onSubmit}>
            <Surface padding={8} radius={RADIUS.lg} tone="raised" className="auth__frame">
              <Surface padding={28} tone="sunken" className="auth__fields">
                {errors.length > 0 && (
                  <div className="form-errors" role="alert">
                    {errors.map((message) => (
                      <p key={message}>{message}</p>
                    ))}
                  </div>
                )}
                {children}
              </Surface>

              <Button type="submit" size="lg" nested disabled={pending} className="auth__submit">
                {pending ? pendingLabel : submitLabel}
              </Button>
            </Surface>
          </form>

          <p className="auth__footer">{footer}</p>
        </div>
      </main>
    </div>
  );
}
