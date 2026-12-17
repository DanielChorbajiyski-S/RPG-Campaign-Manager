import { useState, type FormEvent } from 'react';
import { Link } from 'react-router';
import { ApiError, login } from '../../api/auth';
import { TextField } from '../../components/TextField';
import { useSession } from '../../session/sessionContext';
import { AuthLayout } from './AuthLayout';

export function LoginPage() {
  const { refresh } = useSession();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setErrors([]);
    setPending(true);

    try {
      await login({ email, password });
      // Once the session knows the user, SignedOutOnly moves on to the home page.
      await refresh();
    } catch (error) {
      setErrors(error instanceof ApiError ? error.messages : ['Something went wrong. Try again.']);
      setPending(false);
    }
  }

  return (
    <AuthLayout
      title={
        <>
          Welcome <em>back</em>.
        </>
      }
      lede="Log in to return to your campaigns."
      submitLabel="Log in"
      pendingLabel="Logging in…"
      pending={pending}
      errors={errors}
      onSubmit={handleSubmit}
      footer={
        <>
          New here? <Link to="/register">Create an account</Link>
        </>
      }
    >
      <TextField
        label="Email"
        type="email"
        name="email"
        autoComplete="email"
        required
        autoFocus
        value={email}
        onChange={(e) => setEmail(e.target.value)}
      />
      <TextField
        label="Password"
        type="password"
        name="password"
        autoComplete="current-password"
        required
        value={password}
        onChange={(e) => setPassword(e.target.value)}
      />
    </AuthLayout>
  );
}
