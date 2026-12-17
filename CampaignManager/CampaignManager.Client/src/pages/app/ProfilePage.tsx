import { useRef, useState, type ChangeEvent, type FormEvent, type ReactNode } from 'react';
import {
  BIO_MAX,
  changePassword,
  DISPLAY_NAME_MAX,
  getProfile,
  PICTURE_MAX_BYTES,
  PICTURE_TYPES,
  removeProfilePicture,
  updateProfile,
  uploadProfilePicture,
  type UserProfile,
} from '../../api/account';
import { errorMessages } from '../../api/client';
import { Button } from '../../components/Button';
import { Initial } from '../../components/Initial';
import { Surface } from '../../components/Surface';
import { TextAreaField } from '../../components/TextAreaField';
import { TextField } from '../../components/TextField';
import { useQuery } from '../../hooks/useQuery';
import { useSession } from '../../session/sessionContext';
import { RADIUS } from '../../theme/shape';
import { longDate } from '../../utils/format';
import './ProfilePage.css';

/** The signed-in user's own profile: picture, display name and bio, and password. */
export function ProfilePage() {
  const { refresh } = useSession();
  const { data: profile, errors, loading, reload } = useQuery('my-profile', getProfile);

  // The navigation bar shows the name and picture too: ask the session to fetch them again.
  function handleChanged() {
    reload();
    void refresh();
  }

  return (
    <div className="profile">
      <header className="page-head">
        <div>
          <p className="page-kicker">Your account</p>
          <h1 className="page-title">
            Your <em>profile</em>.
          </h1>
          <p className="page-lede">How other players see you at the table, and how you sign in.</p>
        </div>
      </header>

      {errors && !profile && (
        <div className="form-errors profile__load-errors" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
          <button type="button" className="link profile__retry" onClick={reload}>
            Try again
          </button>
        </div>
      )}

      {loading && !profile && <p className="profile__loading">Loading your profile…</p>}

      {profile && (
        <div className="profile__layout">
          <IdentityCard profile={profile} onChanged={handleChanged} />

          <div className="profile__forms">
            {/* Keyed by id so the form starts from the stored values, then keeps its own edits. */}
            <ProfileForm key={profile.id} profile={profile} onSaved={handleChanged} />
            <PasswordForm email={profile.email} />
          </div>
        </div>
      )}
    </div>
  );
}

/* ---------- Picture and who you are ---------- */

function IdentityCard({ profile, onChanged }: { profile: UserProfile; onChanged: () => void }) {
  const fileInput = useRef<HTMLInputElement>(null);
  const [busy, setBusy] = useState<'uploading' | 'removing' | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const hasPicture = profile.profilePictureUrl !== null;

  async function handleFile(event: ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0];
    event.target.value = ''; // choosing the same file again should still fire a change
    if (!file) return;

    // The API checks everything again; this only saves uploading a file that will be refused.
    if (!PICTURE_TYPES.includes(file.type)) {
      setErrors(['Choose a JPEG, PNG or WebP image.']);
      return;
    }
    if (file.size > PICTURE_MAX_BYTES) {
      setErrors(['The picture is larger than 5 MB. Choose a smaller one.']);
      return;
    }

    setErrors([]);
    setBusy('uploading');
    try {
      await uploadProfilePicture(file);
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setBusy(null);
    }
  }

  async function handleRemove() {
    setErrors([]);
    setBusy('removing');
    try {
      await removeProfilePicture();
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setBusy(null);
    }
  }

  return (
    <aside className="identity">
      <Surface padding={8} radius={RADIUS.lg} tone="raised" className="identity__frame">
        <Surface padding={28} tone="sunken" className="identity__panel">
          <div className={busy === 'uploading' ? 'identity__portrait identity__portrait--busy' : 'identity__portrait'}>
            <Initial name={profile.displayName} imageUrl={profile.profilePictureUrl} size={152} />
          </div>

          <div className="identity__text">
            <h2 className="identity__name">{profile.displayName}</h2>
            <p className="identity__handle">@{profile.userName}</p>
          </div>

          <dl className="identity__facts">
            <div>
              <dt>Email</dt>
              <dd>{profile.email}</dd>
            </div>
            <div>
              <dt>Joined</dt>
              <dd>{longDate(profile.createdAt)}</dd>
            </div>
          </dl>
        </Surface>

        <input
          ref={fileInput}
          type="file"
          accept={PICTURE_TYPES.join(',')}
          className="visually-hidden"
          tabIndex={-1}
          aria-hidden="true"
          onChange={handleFile}
        />

        <div className={hasPicture ? 'identity__actions identity__actions--two' : 'identity__actions'}>
          <Button nested disabled={busy !== null} onClick={() => fileInput.current?.click()}>
            {busy === 'uploading' ? 'Uploading…' : hasPicture ? 'Change picture' : 'Add a picture'}
          </Button>
          {hasPicture && (
            <Button nested variant="ghost" disabled={busy !== null} onClick={handleRemove}>
              {busy === 'removing' ? 'Removing…' : 'Remove'}
            </Button>
          )}
        </div>
      </Surface>

      {errors.length > 0 ? (
        <div className="form-errors identity__note" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
        </div>
      ) : (
        <p className="identity__note identity__hint">JPEG, PNG or WebP, up to 5 MB. Shown as a circle.</p>
      )}
    </aside>
  );
}

/* ---------- Display name and bio ---------- */

function ProfileForm({ profile, onSaved }: { profile: UserProfile; onSaved: () => void }) {
  const [saved, setSaved] = useState({ displayName: profile.displayName, bio: profile.bio ?? '' });
  const [displayName, setDisplayName] = useState(saved.displayName);
  const [bio, setBio] = useState(saved.bio);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);
  const [justSaved, setJustSaved] = useState(false);

  const dirty = displayName.trim() !== saved.displayName || bio.trim() !== saved.bio;

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (displayName.trim() === '') {
      setErrors(['The display name cannot be empty.']);
      return;
    }

    setErrors([]);
    setPending(true);
    try {
      const updated = await updateProfile({ displayName: displayName.trim(), bio: bio.trim() || null });
      const next = { displayName: updated.displayName, bio: updated.bio ?? '' };
      setSaved(next);
      setDisplayName(next.displayName);
      setBio(next.bio);
      setJustSaved(true);
      onSaved();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setPending(false);
    }
  }

  function edit(setter: (value: string) => void) {
    return (event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
      setter(event.target.value);
      setJustSaved(false);
    };
  }

  return (
    <FormPanel
      title="Profile"
      description="Your name and a few words about you, shown to the players at your tables."
      errors={errors}
      status={justSaved && !dirty ? 'Profile saved.' : null}
      submitLabel={pending ? 'Saving…' : 'Save profile'}
      submitDisabled={pending || !dirty}
      onSubmit={handleSubmit}
    >
      <TextField
        label="Display name"
        name="displayName"
        autoComplete="nickname"
        required
        maxLength={DISPLAY_NAME_MAX}
        hint="What other players see at the table."
        value={displayName}
        onChange={edit(setDisplayName)}
      />
      <TextAreaField
        label="Bio"
        name="bio"
        rows={5}
        maxLength={BIO_MAX}
        placeholder="The systems you love, the kind of games you run, when you usually play…"
        value={bio}
        onChange={edit(setBio)}
      />
    </FormPanel>
  );
}

/* ---------- Password ---------- */

const emptyPasswords = { currentPassword: '', newPassword: '', confirmNewPassword: '' };

function PasswordForm({ email }: { email: string }) {
  const [values, setValues] = useState(emptyPasswords);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);
  const [changed, setChanged] = useState(false);

  const filled = values.currentPassword !== '' && values.newPassword !== '' && values.confirmNewPassword !== '';

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (values.newPassword !== values.confirmNewPassword) {
      setErrors(['The new passwords do not match.']);
      return;
    }

    setErrors([]);
    setPending(true);
    try {
      await changePassword(values);
      setValues(emptyPasswords);
      setChanged(true);
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setPending(false);
    }
  }

  function edit(key: keyof typeof emptyPasswords) {
    return (event: ChangeEvent<HTMLInputElement>) => {
      setValues((current) => ({ ...current, [key]: event.target.value }));
      setChanged(false);
    };
  }

  return (
    <FormPanel
      title="Password"
      description="Changing it signs you out everywhere else."
      errors={errors}
      status={changed ? 'Password changed.' : null}
      submitLabel={pending ? 'Changing…' : 'Change password'}
      submitDisabled={pending || !filled}
      onSubmit={handleSubmit}
    >
      {/* Lets password managers file the new password under the right account. */}
      <input type="email" name="username" autoComplete="username" value={email} readOnly hidden />
      <TextField
        label="Current password"
        type="password"
        name="currentPassword"
        autoComplete="current-password"
        required
        value={values.currentPassword}
        onChange={edit('currentPassword')}
      />
      <div className="profile__pair">
        <TextField
          label="New password"
          type="password"
          name="newPassword"
          autoComplete="new-password"
          required
          value={values.newPassword}
          onChange={edit('newPassword')}
        />
        <TextField
          label="Repeat new password"
          type="password"
          name="confirmNewPassword"
          autoComplete="new-password"
          required
          value={values.confirmNewPassword}
          onChange={edit('confirmNewPassword')}
        />
      </div>
      <p className="field__hint">
        At least 6 characters, with an uppercase letter, a lowercase letter, a digit and a symbol.
      </p>
    </FormPanel>
  );
}

/* ---------- Shared frame ---------- */

interface FormPanelProps {
  title: string;
  description: string;
  errors: string[];
  /** Success message shown beside the button. */
  status: string | null;
  submitLabel: string;
  submitDisabled: boolean;
  onSubmit: (event: FormEvent<HTMLFormElement>) => void;
  children: ReactNode;
}

/**
 * Same concentric build as the login form: raised frame -> sunken panel with the fields,
 * and a footer row in the frame whose button takes its radius from the frame.
 */
function FormPanel({ title, description, errors, status, submitLabel, submitDisabled, onSubmit, children }: FormPanelProps) {
  return (
    <form className="form-panel" onSubmit={onSubmit} noValidate>
      <Surface padding={8} radius={RADIUS.lg} tone="raised" className="form-panel__frame">
        <Surface padding={28} tone="sunken" className="form-panel__fields">
          <div className="form-panel__head">
            <h2 className="form-panel__title">{title}</h2>
            <p className="form-panel__description">{description}</p>
          </div>

          {errors.length > 0 && (
            <div className="form-errors" role="alert">
              {errors.map((m) => (
                <p key={m}>{m}</p>
              ))}
            </div>
          )}

          {children}
        </Surface>

        <div className="form-panel__foot">
          <p className="form-panel__status" role="status">
            {status}
          </p>
          <Button type="submit" nested disabled={submitDisabled}>
            {submitLabel}
          </Button>
        </div>
      </Surface>
    </form>
  );
}
