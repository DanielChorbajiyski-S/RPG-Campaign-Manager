import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router';
import { getArchetypes } from '../../api/archetypes';
import { createCharacter } from '../../api/characters';
import { errorMessages } from '../../api/client';
import { Button } from '../../components/Button';
import { CharacterTile } from '../../components/character/CharacterTile';
import { NewCharacterFields } from '../../components/character/NewCharacterFields';
import { Surface } from '../../components/Surface';
import { useQuery } from '../../hooks/useQuery';
import { RADIUS } from '../../theme/shape';
import { CHARACTERS_PATH, characterPath } from './charactersRoutes';
import './NewCharacterPage.css';

/** Create a character: a name and an archetype. Portrait and the rest are done on its sheet afterwards. */
export function NewCharacterPage() {
  const navigate = useNavigate();
  const archetypes = useQuery('archetypes', getArchetypes);

  const [name, setName] = useState('');
  const [archetypeChoice, setArchetypeChoice] = useState<string | null>(null);
  const [errors, setErrors] = useState<string[]>([]);
  const [pending, setPending] = useState(false);

  const archetypeList = archetypes.data ?? [];
  const archetype = archetypeList.find((a) => a.id === (archetypeChoice ?? archetypeList[0]?.id));

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const problems: string[] = [];
    if (name.trim() === '') problems.push('Give your character a name.');
    if (!archetype) problems.push('Choose an archetype.');
    if (problems.length > 0) {
      setErrors(problems);
      return;
    }

    setErrors([]);
    setPending(true);
    try {
      const created = await createCharacter({ name: name.trim(), archetypeId: archetype!.id });
      // Replace: going back from the new sheet returns to the roster, not to an emptied form.
      navigate(characterPath(created.id), { replace: true });
    } catch (error) {
      setErrors(errorMessages(error));
      setPending(false);
    }
  }

  const noArchetypes = archetypes.data !== undefined && archetypes.data.length === 0;

  return (
    <div className="new-character-page">
      <header className="page-head">
        <div>
          <p className="page-kicker">A new hero</p>
          <h1 className="page-title">
            Create a <em>character</em>.
          </h1>
          <p className="page-lede">
            A name and an archetype are enough to begin. The archetype sets the starting stats; the rest is earned at
            the table.
          </p>
        </div>
      </header>

      <div className="new-character-page__layout">
        <form onSubmit={handleSubmit} noValidate>
          <Surface padding={8} radius={RADIUS.lg} tone="raised" className="new-character-page__frame">
            <Surface padding={32} tone="sunken" className="new-character-page__body">
              {errors.length > 0 && (
                <div className="form-errors" role="alert">
                  {errors.map((m) => (
                    <p key={m}>{m}</p>
                  ))}
                </div>
              )}

              {archetypes.errors && (
                <div className="form-errors" role="alert">
                  {archetypes.errors.map((m) => (
                    <p key={m}>{m}</p>
                  ))}
                  <button type="button" className="link new-character-page__retry" onClick={archetypes.reload}>
                    Try again
                  </button>
                </div>
              )}

              {noArchetypes ? (
                <p className="new-character-page__muted">
                  There are no archetypes to choose from yet. An administrator has to add one first.
                </p>
              ) : (
                <NewCharacterFields
                  name={name}
                  onNameChange={setName}
                  archetypes={archetypes.data}
                  archetype={archetype}
                  onArchetypeChange={setArchetypeChoice}
                  autoFocus
                />
              )}
            </Surface>

            <div className="new-character-page__foot">
              <Link className="link new-character-page__cancel" to={CHARACTERS_PATH}>
                Cancel
              </Link>
              <Button type="submit" size="lg" nested disabled={pending || noArchetypes}>
                {pending ? 'Creating…' : 'Create character'}
              </Button>
            </div>
          </Surface>
        </form>

        <aside className="new-character-page__preview" aria-label="Preview">
          <p className="new-character-page__preview-label">On your roster</p>
          <CharacterTile
            character={{
              name: name.trim() || 'Your character',
              portraitUrl: null,
              archetypeName: archetype?.name ?? 'Archetype',
              level: 1,
            }}
          />
          <p className="new-character-page__preview-note">Add a portrait on its sheet afterwards.</p>
        </aside>
      </div>
    </div>
  );
}
