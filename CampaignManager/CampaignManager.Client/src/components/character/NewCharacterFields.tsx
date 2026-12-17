import { useId } from 'react';
import type { Archetype } from '../../api/archetypes';
import { CHARACTER_NAME_MAX } from '../../api/characters';
import { TextField } from '../TextField';
import './NewCharacterFields.css';

interface NewCharacterFieldsProps {
  name: string;
  onNameChange: (name: string) => void;
  /** undefined while loading. */
  archetypes: Archetype[] | undefined;
  /** The archetype shown as chosen (the caller defaults it to the first one). */
  archetype: Archetype | undefined;
  onArchetypeChange: (id: string) => void;
  autoFocus?: boolean;
}

/** Name and archetype for a new character, with the archetype's description and starting stats. */
export function NewCharacterFields({
  name,
  onNameChange,
  archetypes,
  archetype,
  onArchetypeChange,
  autoFocus,
}: NewCharacterFieldsProps) {
  const selectId = useId();

  return (
    <div className="new-character">
      <TextField
        label="Character name"
        name="characterName"
        maxLength={CHARACTER_NAME_MAX}
        placeholder="Ilsa Varrow"
        autoFocus={autoFocus}
        value={name}
        onChange={(e) => onNameChange(e.target.value)}
      />
      <div className="field">
        <label className="field__label" htmlFor={selectId}>
          Archetype
        </label>
        <div className="select-wrap">
          <select
            id={selectId}
            name="archetype"
            className="field__input"
            value={archetype?.id ?? ''}
            onChange={(e) => onArchetypeChange(e.target.value)}
            disabled={!archetypes}
          >
            {!archetypes && <option value="">Loading…</option>}
            {archetypes?.map((a) => (
              <option key={a.id} value={a.id}>
                {a.name}
              </option>
            ))}
          </select>
        </div>
      </div>
      {archetype && (
        <div className="new-character__archetype">
          {archetype.description && <p>{archetype.description}</p>}
          {archetype.baseStats.length > 0 && (
            <ul className="new-character__stats" aria-label="Starting stats">
              {archetype.baseStats.map((stat) => (
                <li key={stat.statId}>
                  <span>{stat.statName}</span>
                  <strong>{stat.baseValue}</strong>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </div>
  );
}
