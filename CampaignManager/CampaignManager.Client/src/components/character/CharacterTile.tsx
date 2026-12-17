import type { CharacterSummary } from '../../api/characters';
import { RADIUS } from '../../theme/shape';
import { Initial } from '../Initial';
import { Surface } from '../Surface';
import './CharacterTile.css';

/** A character on the roster: tall portrait (or the first letter), name, archetype and level. */
export function CharacterTile({ character }: { character: Omit<CharacterSummary, 'id'> }) {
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
