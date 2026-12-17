import { getMyCharacters, type CharacterSummary } from '../../api/characters';
import { Initial } from '../../components/Initial';
import { Sigil } from '../../components/Sigil';
import { Surface } from '../../components/Surface';
import { useQuery } from '../../hooks/useQuery';
import { RADIUS } from '../../theme/shape';
import { plural } from '../../utils/format';
import './CharactersPage.css';

/** The user's characters. Read-only for now; creating and editing come with the character sheet. */
export function CharactersPage() {
  const { data: characters, errors, loading, reload } = useQuery('my-characters', getMyCharacters);

  return (
    <div className="characters">
      <header className="page-head">
        <div>
          <p className="page-kicker">Your roster</p>
          <h1 className="page-title">
            Your <em>characters</em>.
          </h1>
          <p className="page-lede">
            {characters && characters.length > 0
              ? `${plural(characters.length, 'character', 'characters')} ready for the table.`
              : 'Every campaign needs someone to play. Your characters gather here.'}
          </p>
        </div>
      </header>

      {errors && (
        <div className="form-errors characters__errors" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
          <button type="button" className="link characters__retry" onClick={reload}>
            Try again
          </button>
        </div>
      )}

      {loading && !characters && <p className="characters__loading">Loading your characters…</p>}

      {characters && characters.length === 0 && (
        <div className="empty-state characters__empty">
          <Sigil size={56} className="empty-state__mark" />
          <h2 className="empty-state__title">No characters yet</h2>
          <p className="empty-state__text">You will need one to create a campaign or to join one.</p>
        </div>
      )}

      {characters && characters.length > 0 && (
        <ul className="characters__grid">
          {characters.map((character) => (
            <li key={character.id}>
              <CharacterTile character={character} />
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

function CharacterTile({ character }: { character: CharacterSummary }) {
  return (
    <Surface padding={6} radius={RADIUS.lg} tone="raised" className="character-tile">
      <Surface padding={0} tone="sunken" bordered={false} className="character-tile__portrait">
        {character.portraitUrl ? (
          <img src={character.portraitUrl} alt={`Portrait of ${character.name}`} />
        ) : (
          <Initial name={character.name} size={88} />
        )}
      </Surface>
      <div className="character-tile__text">
        <h2 className="character-tile__name">{character.name}</h2>
        <p className="character-tile__detail">
          {character.archetypeName} · Level {character.level}
        </p>
      </div>
    </Surface>
  );
}
