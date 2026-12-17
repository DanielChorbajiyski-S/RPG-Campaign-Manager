import { useState, type ChangeEvent, type FormEvent } from 'react';
import { Link } from 'react-router';
import { ApiError, register, type RegisterRequest } from '../../api/auth';
import { TextField } from '../../components/TextField';
import { useSession } from '../../session/sessionContext';
import { AuthLayout } from './AuthLayout';

// Mirrors RegisterDto / DbConstraints.UserConstants on the API.
const MAX_USERNAME = 256;
const MAX_EMAIL = 256;
const MAX_DISPLAY_NAME = 50;

const emptyForm: RegisterRequest = {
  userName: '',
  displayName: '',
  email: '',
  password: '',
  confirmPassword: '',
};

export function RegisterPage() {
  const { refresh } = useSession();
  const [form, setForm] = useState<RegisterRequest>(emptyForm);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  function update(event: ChangeEvent<HTMLInputElement>) {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (form.password !== form.confirmPassword) {
      setErrors(['The passwords do not match.']);
      return;
    }

    setErrors([]);
    setPending(true);

    try {
      await register(form); // The API signs the new user in on success.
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
          Join the <em>table</em>.
        </>
      }
      lede="Create an account to run a campaign or find one to play in."
      submitLabel="Create account"
      pendingLabel="Creating account…"
      pending={pending}
      errors={errors}
      onSubmit={handleSubmit}
      footer={
        <>
          Already have an account? <Link to="/login">Log in</Link>
        </>
      }
    >
      <TextField
        label="Username"
        name="userName"
        autoComplete="username"
        required
        autoFocus
        maxLength={MAX_USERNAME}
        value={form.userName}
        onChange={update}
      />
      <TextField
        label="Display name"
        name="displayName"
        autoComplete="nickname"
        required
        maxLength={MAX_DISPLAY_NAME}
        hint="What other players see at the table."
        value={form.displayName}
        onChange={update}
      />
      <TextField
        label="Email"
        type="email"
        name="email"
        autoComplete="email"
        required
        maxLength={MAX_EMAIL}
        value={form.email}
        onChange={update}
      />
      <TextField
        label="Password"
        type="password"
        name="password"
        autoComplete="new-password"
        required
        minLength={6}
        hint="At least 6 characters, with an uppercase letter, a lowercase letter, a digit and a symbol."
        value={form.password}
        onChange={update}
      />
      <TextField
        label="Confirm password"
        type="password"
        name="confirmPassword"
        autoComplete="new-password"
        required
        value={form.confirmPassword}
        onChange={update}
      />
    </AuthLayout>
  );
}
