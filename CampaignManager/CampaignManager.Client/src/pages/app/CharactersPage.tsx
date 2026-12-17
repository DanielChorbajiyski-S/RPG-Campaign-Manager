import { Link, useLocation, useNavigate } from 'react-router';
import { getMyCharacters } from '../../api/characters';
import { CharacterTile } from '../../components/character/CharacterTile';
import { Sigil } from '../../components/Sigil';
import { useQuery } from '../../hooks/useQuery';
import { plural } from '../../utils/format';
import { characterPath, NEW_CHARACTER_PATH, type CharacterDeletedState } from './charactersRoutes';
import './CharactersPage.css';

/** The user's characters. Each tile opens its character sheet. */
export function CharactersPage() {
  const { data: characters, errors, loading, reload } = useQuery('my-characters', getMyCharacters);
  const location = useLocation();
  const navigate = useNavigate();
  const deleted = (location.state as CharacterDeletedState | null)?.deleted;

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
        <div className="page-actions">
          <Link className="button button--accent button--lg" to={NEW_CHARACTER_PATH}>
            New character
          </Link>
        </div>
      </header>

      {deleted && (
        <div className="page-notice" role="status">
          <p>
            <strong>{deleted}</strong> has been retired.
          </p>
          {/* Clear the state so the notice does not come back on refresh. */}
          <button
            type="button"
            className="link page-notice__close"
            onClick={() => navigate(location.pathname, { replace: true })}
          >
            Dismiss
          </button>
        </div>
      )}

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
          <Link className="button button--accent" to={NEW_CHARACTER_PATH}>
            Create your first character
          </Link>
        </div>
      )}

      {characters && characters.length > 0 && (
        <ul className="characters__grid">
          {characters.map((character) => (
            <li key={character.id}>
              <Link
                to={characterPath(character.id)}
                className="character-link"
                aria-label={`Open ${character.name}'s sheet`}
              >
                <CharacterTile character={character} />
              </Link>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
