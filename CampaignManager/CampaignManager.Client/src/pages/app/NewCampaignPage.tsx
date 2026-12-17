import { useRef, useState, type FormEvent, type ReactNode } from 'react';
import { Link, useNavigate } from 'react-router';
import { getArchetypes } from '../../api/archetypes';
import {
  CAMPAIGN_DESCRIPTION_MAX,
  CAMPAIGN_NAME_MAX,
  createCampaign,
  SEATS_MAX,
  SEATS_MIN,
  type CampaignSummary,
} from '../../api/campaigns';
import { createCharacter, getMyCharacters, type CharacterSummary } from '../../api/characters';
import { errorMessages } from '../../api/client';
import { getTags, type CampaignTag } from '../../api/tags';
import { Button } from '../../components/Button';
import { CampaignCard } from '../../components/campaign/CampaignCard';
import { NewCharacterFields } from '../../components/character/NewCharacterFields';
import { Initial } from '../../components/Initial';
import { SegmentedControl } from '../../components/SegmentedControl';
import { Surface } from '../../components/Surface';
import { TextAreaField } from '../../components/TextAreaField';
import { TextField } from '../../components/TextField';
import { useQuery } from '../../hooks/useQuery';
import { HOME_PATH, useSession } from '../../session/sessionContext';
import { RADIUS } from '../../theme/shape';
import './NewCampaignPage.css';

const NEW_CHARACTER = 'new';
const DEFAULT_SEATS = 4;

type Visibility = 'public' | 'private';

/** What My campaigns shows after a campaign was created (passed in the location state). */
export interface CampaignCreatedState {
  created: { name: string; isPublic: boolean };
}

/** Start a campaign: the user becomes its GM and plays one of their characters in it. */
export function NewCampaignPage() {
  const navigate = useNavigate();
  const { session } = useSession();
  const characters = useQuery('my-characters', getMyCharacters);
  const tags = useQuery('tags', getTags);
  const archetypes = useQuery('archetypes', getArchetypes);

  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [visibility, setVisibility] = useState<Visibility>('public');
  const [seats, setSeats] = useState(DEFAULT_SEATS);
  const [tagIds, setTagIds] = useState<string[]>([]);
  const [characterChoice, setCharacterChoice] = useState<string | null>(null);
  const [newCharacterName, setNewCharacterName] = useState('');
  const [archetypeChoice, setArchetypeChoice] = useState<string | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);
  const errorsRef = useRef<HTMLDivElement>(null);

  // The submit button is at the bottom and the errors at the top of a long form: bring them into view.
  function showErrors(messages: string[]) {
    setErrors(messages);
    requestAnimationFrame(() => errorsRef.current?.scrollIntoView({ behavior: 'smooth', block: 'center' }));
  }

  // Until the user picks, play their first character; with none yet, make a new one.
  const myCharacters = characters.data ?? [];
  const selectedCharacter = characterChoice ?? (characters.data ? (myCharacters[0]?.id ?? NEW_CHARACTER) : null);
  const archetypeList = archetypes.data ?? [];
  const selectedArchetype = archetypeList.find((a) => a.id === (archetypeChoice ?? archetypeList[0]?.id));

  function toggleTag(id: string) {
    setTagIds((current) => (current.includes(id) ? current.filter((t) => t !== id) : [...current, id]));
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const problems: string[] = [];
    if (name.trim() === '') problems.push('Give the campaign a name.');
    if (selectedCharacter === null) problems.push('Choose the character you will play.');
    if (selectedCharacter === NEW_CHARACTER) {
      if (newCharacterName.trim() === '') problems.push('Name your new character.');
      if (!selectedArchetype) problems.push('Choose an archetype for your new character.');
    }
    if (problems.length > 0) {
      showErrors(problems);
      return;
    }

    setErrors([]);
    setPending(true);

    try {
      let characterId = selectedCharacter!;

      if (characterId === NEW_CHARACTER) {
        const created = await createCharacter({ name: newCharacterName.trim(), archetypeId: selectedArchetype!.id });
        characterId = created.id;
        // If the campaign step fails, a retry must not create the character twice.
        setCharacterChoice(created.id);
        setNewCharacterName('');
        characters.reload();
      }

      await createCampaign({
        name: name.trim(),
        description: description.trim() || null,
        isPublic: visibility === 'public',
        maxPlayers: seats,
        tagIds,
        characterId,
      });

      const state: CampaignCreatedState = { created: { name: name.trim(), isPublic: visibility === 'public' } };
      navigate(HOME_PATH, { state });
    } catch (error) {
      showErrors(errorMessages(error));
      setPending(false);
    }
  }

  const loadErrors = characters.errors ?? archetypes.errors;

  const preview: CampaignSummary = {
    id: 'preview',
    name: name.trim() || 'Your campaign',
    description: description.trim() || null,
    status: 'Recruiting',
    isPublic: visibility === 'public',
    maxPlayers: seats,
    playerCount: 1,
    creatorDisplayName: session.status === 'signedIn' ? session.user.displayName : null,
    createdAt: new Date().toISOString(),
    tags: (tags.data ?? []).filter((t) => tagIds.includes(t.id)),
  };

  return (
    <div className="new-campaign">
      <header className="page-head">
        <div>
          <p className="page-kicker">A new table</p>
          <h1 className="page-title">
            Start a <em>campaign</em>.
          </h1>
          <p className="page-lede">
            Set the scene, choose your seat, and open the doors. You will run it as its game master, and play in it too.
          </p>
        </div>
      </header>

      <div className="new-campaign__layout">
        <form className="new-campaign__form" onSubmit={handleSubmit} noValidate>
          <Surface padding={8} radius={RADIUS.lg} tone="raised" className="new-campaign__frame">
            <Surface padding={32} tone="sunken" className="new-campaign__page">
              {errors.length > 0 && (
                <div ref={errorsRef} className="form-errors" role="alert">
                  {errors.map((m) => (
                    <p key={m}>{m}</p>
                  ))}
                </div>
              )}

              <Section numeral="I" title="The tale" hint="What players see first on the notice board.">
                <TextField
                  label="Name"
                  name="name"
                  required
                  autoFocus
                  maxLength={CAMPAIGN_NAME_MAX}
                  placeholder="The Shattered Crown"
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                />
                <TextAreaField
                  label="Pitch"
                  name="description"
                  rows={5}
                  maxLength={CAMPAIGN_DESCRIPTION_MAX}
                  placeholder="The hook, the tone, the system you play, and when the table meets."
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                />
              </Section>

              <Section numeral="II" title="The table" hint="Seats count everyone who plays, you included.">
                <SeatPicker seats={seats} onChange={setSeats} />

                <div className="field">
                  <span className="field__label" id="visibility-label">
                    Who can join
                  </span>
                  <SegmentedControl<Visibility>
                    label="Who can join"
                    options={[
                      { value: 'public', label: 'Anyone can apply' },
                      { value: 'private', label: 'Invitation only' },
                    ]}
                    value={visibility}
                    onChange={setVisibility}
                  />
                  <p className="field__hint">
                    {visibility === 'public'
                      ? 'Listed on the notice board. Players apply, and you choose who joins.'
                      : 'Hidden from the notice board. Only players you invite can join.'}
                  </p>
                </div>
              </Section>

              <Section numeral="III" title="Tags" hint="Help the right players find it. Pick as many as fit.">
                <TagPicker tags={tags.data} selected={tagIds} onToggle={toggleTag} />
              </Section>

              <Section
                numeral="IV"
                title="Your seat"
                hint="The game master plays too. Choose who you bring to the table."
              >
                {loadErrors && (
                  <div className="form-errors" role="alert">
                    {loadErrors.map((m) => (
                      <p key={m}>{m}</p>
                    ))}
                  </div>
                )}

                {!characters.data && !characters.errors && (
                  <p className="new-campaign__muted">Loading your characters…</p>
                )}

                {characters.data && (
                  <div className="character-choices" role="radiogroup" aria-label="Your character">
                    {myCharacters.map((character) => (
                      <CharacterChoice
                        key={character.id}
                        character={character}
                        checked={selectedCharacter === character.id}
                        onSelect={() => setCharacterChoice(character.id)}
                      />
                    ))}
                    <ChoiceCard
                      checked={selectedCharacter === NEW_CHARACTER}
                      onSelect={() => setCharacterChoice(NEW_CHARACTER)}
                      mark={
                        <span className="character-choice__new" aria-hidden="true">
                          +
                        </span>
                      }
                      title="A new character"
                      detail={myCharacters.length === 0 ? 'You have none yet' : 'Create one for this tale'}
                    />
                  </div>
                )}

                {selectedCharacter === NEW_CHARACTER && (
                  <NewCharacterFields
                    name={newCharacterName}
                    onNameChange={setNewCharacterName}
                    archetypes={archetypes.data}
                    archetype={selectedArchetype}
                    onArchetypeChange={setArchetypeChoice}
                  />
                )}
              </Section>
            </Surface>

            <div className="new-campaign__foot">
              <Link className="link new-campaign__cancel" to={HOME_PATH}>
                Cancel
              </Link>
              <Button type="submit" size="lg" nested disabled={pending}>
                {pending ? 'Opening the doors…' : 'Start the campaign'}
              </Button>
            </div>
          </Surface>
        </form>

        <aside className="new-campaign__preview" aria-label="Preview">
          <p className="new-campaign__preview-label">
            {visibility === 'public' ? 'On the notice board' : 'Seen only by those you invite'}
          </p>
          <div inert>
            <CampaignCard campaign={preview} />
          </div>
        </aside>
      </div>
    </div>
  );
}

function Section({
  numeral,
  title,
  hint,
  children,
}: {
  numeral: string;
  title: string;
  hint: string;
  children: ReactNode;
}) {
  return (
    <section className="form-section">
      <header className="form-section__head">
        <span className="form-section__numeral" aria-hidden="true">
          {numeral}
        </span>
        <div>
          <h2 className="form-section__title">{title}</h2>
          <p className="form-section__hint">{hint}</p>
        </div>
      </header>
      <div className="form-section__body">{children}</div>
    </section>
  );
}

/** − n + with a pip per seat; the first pip is the GM's own seat. */
function SeatPicker({ seats, onChange }: { seats: number; onChange: (seats: number) => void }) {
  return (
    <div className="field">
      <span className="field__label" id="seats-label">
        Seats
      </span>
      <div className="seat-picker" role="group" aria-labelledby="seats-label">
        <button
          type="button"
          className="step-button"
          aria-label="One seat fewer"
          disabled={seats <= SEATS_MIN}
          onClick={() => onChange(seats - 1)}
        >
          −
        </button>
        <output className="seat-picker__count" aria-live="polite">
          {seats}
        </output>
        <button
          type="button"
          className="step-button"
          aria-label="One seat more"
          disabled={seats >= SEATS_MAX}
          onClick={() => onChange(seats + 1)}
        >
          +
        </button>
        <span className="seat-picker__pips" aria-hidden="true">
          {Array.from({ length: seats }, (_, i) => (
            <span key={i} className={i === 0 ? 'pip pip--taken' : 'pip'} />
          ))}
        </span>
        <span className="seat-picker__text">
          You and {seats - 1} {seats - 1 === 1 ? 'player' : 'players'}
        </span>
      </div>
    </div>
  );
}

function TagPicker({
  tags,
  selected,
  onToggle,
}: {
  tags: CampaignTag[] | undefined;
  selected: string[];
  onToggle: (id: string) => void;
}) {
  if (!tags) return <p className="new-campaign__muted">Loading tags…</p>;
  if (tags.length === 0) return <p className="new-campaign__muted">No tags exist yet.</p>;

  return (
    <ul className="tag-picker">
      {tags.map((tag) => {
        const on = selected.includes(tag.id);
        return (
          <li key={tag.id}>
            <button
              type="button"
              className={on ? 'tag-toggle tag-toggle--on' : 'tag-toggle'}
              aria-pressed={on}
              title={tag.description ?? undefined}
              onClick={() => onToggle(tag.id)}
            >
              {tag.name}
            </button>
          </li>
        );
      })}
    </ul>
  );
}

function CharacterChoice({
  character,
  checked,
  onSelect,
}: {
  character: CharacterSummary;
  checked: boolean;
  onSelect: () => void;
}) {
  return (
    <ChoiceCard
      checked={checked}
      onSelect={onSelect}
      mark={<Initial name={character.name} imageUrl={character.portraitUrl} size={40} />}
      title={character.name}
      detail={`${character.archetypeName} · Level ${character.level}`}
    />
  );
}

function ChoiceCard({
  checked,
  onSelect,
  mark,
  title,
  detail,
}: {
  checked: boolean;
  onSelect: () => void;
  mark: ReactNode;
  title: string;
  detail: string;
}) {
  return (
    <button
      type="button"
      role="radio"
      aria-checked={checked}
      className={checked ? 'character-choice character-choice--on' : 'character-choice'}
      onClick={onSelect}
    >
      {mark}
      <span className="character-choice__text">
        <span className="character-choice__name">{title}</span>
        <span className="character-choice__detail">{detail}</span>
      </span>
    </button>
  );
}
