import { useRef, useState, type ChangeEvent, type FormEvent, type ReactNode } from 'react';
import { Link, useNavigate, useParams } from 'react-router';
import { PICTURE_MAX_BYTES, PICTURE_TYPES } from '../../api/account';
import {
  allocateStatPoints,
  CHARACTER_NAME_MAX,
  deleteCharacter,
  getCharacter,
  removePortrait,
  renameCharacter,
  setItemEquipped,
  uploadPortrait,
  type CharacterDetails,
  type CharacterItem,
  type CharacterStat,
} from '../../api/characters';
import { errorMessages } from '../../api/client';
import { Button } from '../../components/Button';
import { Initial } from '../../components/Initial';
import { Surface } from '../../components/Surface';
import { TextField } from '../../components/TextField';
import { useQuery } from '../../hooks/useQuery';
import { useSession } from '../../session/sessionContext';
import { RADIUS } from '../../theme/shape';
import { longDate, plural } from '../../utils/format';
import { CHARACTERS_PATH, type CharacterDeletedState } from './charactersRoutes';
import './CharacterSheetPage.css';

/**
 * One character, as a full sheet: portrait, stats and inventory.
 * Any player may look (GMs read applicants' characters); only the owner gets the controls.
 */
export function CharacterSheetPage() {
  const { id = '' } = useParams();
  const { session } = useSession();
  const { data, errors, loading, reload } = useQuery(`character:${id}`, (signal) => getCharacter(id, signal));

  // While another character loads, don't show the previous one under the new address.
  const character = data?.id === id ? data : undefined;
  const isOwner = character !== undefined && session.status === 'signedIn' && session.user.id === character.userId;

  return (
    <div className="sheet">
      <Link to={CHARACTERS_PATH} className="link sheet__back">
        ← Your characters
      </Link>

      {errors && !character && (
        <div className="form-errors sheet__load-errors" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
          <button type="button" className="link sheet__retry" onClick={reload}>
            Try again
          </button>
        </div>
      )}

      {loading && !character && <p className="sheet__loading">Unrolling the character sheet…</p>}

      {character && (
        // Keyed by id: local edits (rename, pending points) never carry over to another character.
        <Sheet key={character.id} character={character} isOwner={isOwner} onChanged={reload} />
      )}
    </div>
  );
}

interface SheetProps {
  character: CharacterDetails;
  isOwner: boolean;
  onChanged: () => void;
}

function Sheet({ character, isOwner, onChanged }: SheetProps) {
  return (
    <>
      <SheetHeader character={character} isOwner={isOwner} onChanged={onChanged} />

      <div className="sheet__layout">
        <PortraitCard character={character} isOwner={isOwner} onChanged={onChanged} />

        <div className="sheet__panels">
          <StatsPanel character={character} isOwner={isOwner} onChanged={onChanged} />
          <InventoryPanel character={character} isOwner={isOwner} onChanged={onChanged} />
          {isOwner && <RetirePanel character={character} />}
        </div>
      </div>
    </>
  );
}

/* ---------- Name ---------- */

function SheetHeader({ character, isOwner, onChanged }: SheetProps) {
  const [editing, setEditing] = useState(false);
  const [name, setName] = useState(character.name);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  function startEditing() {
    setName(character.name);
    setErrors([]);
    setEditing(true);
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const trimmed = name.trim();
    if (trimmed === '') {
      setErrors(['The name cannot be empty.']);
      return;
    }
    if (trimmed === character.name) {
      setEditing(false);
      return;
    }

    setErrors([]);
    setPending(true);
    try {
      await renameCharacter(character.id, trimmed);
      setEditing(false);
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setPending(false);
    }
  }

  return (
    <header className="page-head sheet__head">
      <div className="sheet__heading">
        <p className="page-kicker">Character sheet</p>

        {editing ? (
          <form className="rename" onSubmit={handleSubmit} noValidate>
            <TextField
              label="Name"
              name="name"
              autoFocus
              required
              maxLength={CHARACTER_NAME_MAX}
              value={name}
              onChange={(event) => setName(event.target.value)}
              onKeyDown={(event) => {
                if (event.key === 'Escape') setEditing(false);
              }}
              className="rename__field"
            />
            <div className="rename__actions">
              <Button type="submit" disabled={pending}>
                {pending ? 'Saving…' : 'Save name'}
              </Button>
              <Button variant="ghost" disabled={pending} onClick={() => setEditing(false)}>
                Cancel
              </Button>
            </div>
            {errors.length > 0 && (
              <div className="form-errors rename__errors" role="alert">
                {errors.map((m) => (
                  <p key={m}>{m}</p>
                ))}
              </div>
            )}
          </form>
        ) : (
          <h1 className="page-title sheet__name">{character.name}</h1>
        )}

        <p className="page-lede sheet__lede">
          <em>{character.archetypeName}</em> · Level {character.level}
        </p>
      </div>

      {isOwner && !editing && (
        <div className="page-actions">
          <Button variant="ghost" onClick={startEditing}>
            Rename
          </Button>
        </div>
      )}
    </header>
  );
}

/* ---------- Portrait and the numbers that don't fit a stat ---------- */

function PortraitCard({ character, isOwner, onChanged }: SheetProps) {
  const fileInput = useRef<HTMLInputElement>(null);
  const [busy, setBusy] = useState<'uploading' | 'removing' | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const hasPortrait = character.portraitUrl !== null;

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
      setErrors(['The portrait is larger than 5 MB. Choose a smaller one.']);
      return;
    }

    await run('uploading', () => uploadPortrait(character.id, file));
  }

  async function run(kind: 'uploading' | 'removing', action: () => Promise<unknown>) {
    setErrors([]);
    setBusy(kind);
    try {
      await action();
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setBusy(null);
    }
  }

  return (
    <aside className="portrait-card">
      <Surface padding={8} radius={RADIUS.lg} tone="raised" className="portrait-card__frame">
        <Surface
          padding={0}
          tone="sunken"
          className={busy === 'uploading' ? 'portrait-card__image portrait-card__image--busy' : 'portrait-card__image'}
        >
          {character.portraitUrl ? (
            <img src={character.portraitUrl} alt={`Portrait of ${character.name}`} />
          ) : (
            <Initial name={character.name} size={120} />
          )}
        </Surface>

        <dl className="portrait-card__facts">
          <div>
            <dt>Level</dt>
            <dd>{character.level}</dd>
          </div>
          <div>
            <dt>Experience</dt>
            <dd>{character.experiencePoints.toLocaleString('en-GB')} XP</dd>
          </div>
          <div>
            <dt>Unspent points</dt>
            <dd className={character.availableStatPoints > 0 ? 'portrait-card__points' : undefined}>
              {character.availableStatPoints}
            </dd>
          </div>
          <div>
            <dt>Created</dt>
            <dd>{longDate(character.createdAt)}</dd>
          </div>
        </dl>

        {isOwner && (
          <>
            <input
              ref={fileInput}
              type="file"
              accept={PICTURE_TYPES.join(',')}
              className="visually-hidden"
              tabIndex={-1}
              aria-hidden="true"
              onChange={handleFile}
            />
            <div
              className={hasPortrait ? 'portrait-card__actions portrait-card__actions--two' : 'portrait-card__actions'}
            >
              <Button nested disabled={busy !== null} onClick={() => fileInput.current?.click()}>
                {busy === 'uploading' ? 'Uploading…' : hasPortrait ? 'Change portrait' : 'Add a portrait'}
              </Button>
              {hasPortrait && (
                <Button
                  nested
                  variant="ghost"
                  disabled={busy !== null}
                  onClick={() => run('removing', () => removePortrait(character.id))}
                >
                  {busy === 'removing' ? 'Removing…' : 'Remove'}
                </Button>
              )}
            </div>
          </>
        )}
      </Surface>

      {errors.length > 0 ? (
        <div className="form-errors portrait-card__note" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
        </div>
      ) : (
        isOwner && <p className="portrait-card__note portrait-card__hint">JPEG, PNG or WebP, up to 5 MB.</p>
      )}
    </aside>
  );
}

/* ---------- Stats ---------- */

function StatsPanel({ character, isOwner, onChanged }: SheetProps) {
  // Points placed on each stat but not yet sent, by stat id.
  const [placed, setPlaced] = useState<Record<string, number>>({});
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  const canSpend = isOwner && character.availableStatPoints > 0;
  const placedTotal = Object.values(placed).reduce((sum, n) => sum + n, 0);
  const left = character.availableStatPoints - placedTotal;

  // Bars are relative to the strongest stat on this sheet, pending points included.
  const highest = Math.max(1, ...character.stats.map((s) => s.totalValue + (placed[s.statId] ?? 0)));

  function place(statId: string, change: number) {
    setErrors([]);
    setPlaced((current) => {
      const next = { ...current, [statId]: Math.max(0, (current[statId] ?? 0) + change) };
      if (next[statId] === 0) delete next[statId];
      return next;
    });
  }

  async function handleSpend() {
    const allocations = Object.entries(placed).map(([statId, points]) => ({ statId, points }));
    setErrors([]);
    setPending(true);
    try {
      await allocateStatPoints(character.id, allocations);
      setPlaced({});
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setPending(false);
    }
  }

  const footer = canSpend ? (
    <>
      <p className="panel__status" role="status">
        {placedTotal === 0
          ? `${plural(character.availableStatPoints, 'point', 'points')} to spend.`
          : `${plural(placedTotal, 'point', 'points')} placed, ${left} left.`}
      </p>
      <div className="panel__buttons">
        {placedTotal > 0 && (
          <Button nested variant="ghost" disabled={pending} onClick={() => setPlaced({})}>
            Reset
          </Button>
        )}
        <Button nested disabled={pending || placedTotal === 0} onClick={handleSpend}>
          {pending ? 'Spending…' : 'Spend points'}
        </Button>
      </div>
    </>
  ) : null;

  return (
    <Panel
      title="Stats"
      description={
        canSpend
          ? 'Place your unspent points, then confirm. Spent points cannot be taken back.'
          : 'Base value, plus whatever the equipped gear adds.'
      }
      errors={errors}
      footer={footer}
    >
      {character.stats.length === 0 ? (
        <p className="panel__empty">This character has no stats yet.</p>
      ) : (
        <ul className="stats">
          {character.stats.map((stat) => (
            <StatRow
              key={stat.statId}
              stat={stat}
              placed={placed[stat.statId] ?? 0}
              highest={highest}
              canSpend={canSpend}
              canAdd={left > 0 && !pending}
              onPlace={(change) => place(stat.statId, change)}
            />
          ))}
        </ul>
      )}
    </Panel>
  );
}

interface StatRowProps {
  stat: CharacterStat;
  placed: number;
  highest: number;
  canSpend: boolean;
  canAdd: boolean;
  onPlace: (change: number) => void;
}

function StatRow({ stat, placed, highest, canSpend, canAdd, onPlace }: StatRowProps) {
  const shown = stat.totalValue + placed;
  const percent = (value: number) => `${(Math.max(0, value) / highest) * 100}%`;

  return (
    <li className={placed > 0 ? 'stat stat--placed' : 'stat'}>
      <div className="stat__label">
        <span className="stat__name">{stat.statName}</span>
        <span className="stat__breakdown">
          {stat.value}
          {stat.equipmentBonus !== 0 && ` ${stat.equipmentBonus > 0 ? '+' : '−'} ${Math.abs(stat.equipmentBonus)} gear`}
          {placed > 0 && ` + ${placed} new`}
        </span>
      </div>

      {/* Base value, then gear, then the points being placed: three lengths on one rule. */}
      <div className="stat__bar" aria-hidden="true">
        <span className="stat__fill stat__fill--base" style={{ width: percent(stat.value) }} />
        {stat.equipmentBonus > 0 && (
          <span className="stat__fill stat__fill--gear" style={{ width: percent(stat.equipmentBonus) }} />
        )}
        {placed > 0 && <span className="stat__fill stat__fill--new" style={{ width: percent(placed) }} />}
      </div>

      <div className="stat__value">
        {canSpend && (
          <button
            type="button"
            className="step-button stat__step"
            aria-label={`One point less on ${stat.statName}`}
            disabled={placed === 0}
            onClick={() => onPlace(-1)}
          >
            −
          </button>
        )}
        <output className="stat__total" aria-label={`${stat.statName}: ${shown}`}>
          {shown}
        </output>
        {canSpend && (
          <button
            type="button"
            className="step-button stat__step"
            aria-label={`One point more on ${stat.statName}`}
            disabled={!canAdd}
            onClick={() => onPlace(1)}
          >
            +
          </button>
        )}
      </div>
    </li>
  );
}

/* ---------- Inventory ---------- */

function InventoryPanel({ character, isOwner, onChanged }: SheetProps) {
  const [busyItem, setBusyItem] = useState<string | null>(null);
  const [errors, setErrors] = useState<string[]>([]);

  // Worn gear first, then the rest of the pack.
  const items = [...character.items].sort(
    (a, b) => Number(b.isEquipped) - Number(a.isEquipped) || a.name.localeCompare(b.name),
  );
  const equipped = items.filter((i) => i.isEquipped).length;

  async function toggle(item: CharacterItem) {
    setErrors([]);
    setBusyItem(item.itemId);
    try {
      await setItemEquipped(character.id, item.itemId, !item.isEquipped);
      onChanged();
    } catch (error) {
      setErrors(errorMessages(error));
    } finally {
      setBusyItem(null);
    }
  }

  return (
    <Panel
      title="Inventory"
      description={
        items.length === 0
          ? 'Items are granted by the game master during a campaign.'
          : `${plural(items.length, 'item', 'items')}, ${equipped} equipped. Only equipped items count toward stats.`
      }
      errors={errors}
    >
      {items.length === 0 ? (
        <p className="panel__empty">Nothing in the pack yet.</p>
      ) : (
        <ul className="items">
          {items.map((item) => (
            <li key={item.itemId} className={item.isEquipped ? 'item item--equipped' : 'item'}>
              <div className="item__text">
                <h3 className="item__name">
                  {item.name}
                  {item.isEquipped && <span className="item__badge">Equipped</span>}
                </h3>
                {item.description && <p className="item__description">{item.description}</p>}
                {item.bonuses.length > 0 && (
                  <ul className="item__bonuses" aria-label="Bonuses">
                    {item.bonuses.map((bonus) => (
                      <li key={bonus.statId}>
                        {bonus.bonusValue > 0 ? '+' : '−'}
                        {Math.abs(bonus.bonusValue)} {bonus.statName}
                      </li>
                    ))}
                  </ul>
                )}
              </div>
              {isOwner && (
                <Button
                  size="sm"
                  variant={item.isEquipped ? 'ghost' : 'accent'}
                  disabled={busyItem !== null}
                  onClick={() => toggle(item)}
                >
                  {busyItem === item.itemId ? '…' : item.isEquipped ? 'Unequip' : 'Equip'}
                </Button>
              )}
            </li>
          ))}
        </ul>
      )}
    </Panel>
  );
}

/* ---------- Delete ---------- */

function RetirePanel({ character }: { character: CharacterDetails }) {
  const navigate = useNavigate();
  const [confirming, setConfirming] = useState(false);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  async function handleDelete() {
    setErrors([]);
    setPending(true);
    try {
      await deleteCharacter(character.id);
      const state: CharacterDeletedState = { deleted: character.name };
      navigate(CHARACTERS_PATH, { state });
    } catch (error) {
      setErrors(errorMessages(error));
      setPending(false);
    }
  }

  const footer = confirming ? (
    <>
      <p className="panel__status panel__status--danger" role="status">
        Delete {character.name} for good?
      </p>
      <div className="panel__buttons">
        <Button nested variant="ghost" disabled={pending} onClick={() => setConfirming(false)}>
          Keep
        </Button>
        <Button nested variant="danger" disabled={pending} onClick={handleDelete}>
          {pending ? 'Deleting…' : 'Delete'}
        </Button>
      </div>
    </>
  ) : (
    <>
      <span />
      <Button nested variant="danger" onClick={() => setConfirming(true)}>
        Delete character
      </Button>
    </>
  );

  return (
    <Panel
      title="Retire"
      description="Deleting removes the character with its stats and items. Campaigns it played in keep their history. A character still playing in a running campaign has to leave it first."
      errors={errors}
      footer={footer}
    />
  );
}

/* ---------- Shared frame ---------- */

interface PanelProps {
  title: string;
  description: string;
  errors: string[];
  /** A row in the frame under the panel: status text on the left, buttons on the right. */
  footer?: ReactNode;
  children?: ReactNode;
}

/** Raised frame -> sunken body, with an optional footer row whose buttons take their radius from the frame. */
function Panel({ title, description, errors, footer, children }: PanelProps) {
  return (
    <section className="panel">
      <Surface padding={8} radius={RADIUS.lg} tone="raised" className="panel__frame">
        <Surface padding={28} tone="sunken" className="panel__body">
          <div>
            <h2 className="panel__title">{title}</h2>
            <p className="panel__description">{description}</p>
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

        {footer && <div className="panel__foot">{footer}</div>}
      </Surface>
    </section>
  );
}
