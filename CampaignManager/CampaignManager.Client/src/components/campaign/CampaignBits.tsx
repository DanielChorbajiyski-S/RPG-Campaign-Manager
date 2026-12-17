import type { CampaignStatus } from '../../api/campaigns';
import type { CampaignTag } from '../../api/tags';
import './CampaignBits.css';

const statusText: Record<CampaignStatus, string> = {
  Recruiting: 'Recruiting',
  Active: 'In play',
  Completed: 'Concluded',
};

export function StatusLabel({ status }: { status: CampaignStatus }) {
  return (
    <span className={`status-label status-label--${status.toLowerCase()}`}>
      <span className="status-label__dot" aria-hidden="true" />
      {statusText[status]}
    </span>
  );
}

/** One pip per seat at the table, filled for every seat taken (the GM included). */
export function SeatPips({ taken, total }: { taken: number; total: number }) {
  const full = taken >= total;

  return (
    <div className="seats-meter">
      <span className="seats-meter__count">
        {taken}
        <span className="seats-meter__total">/{total}</span>
      </span>
      <span className="seats-meter__pips" aria-hidden="true">
        {Array.from({ length: total }, (_, i) => (
          <span key={i} className={i < taken ? 'pip pip--taken' : 'pip'} />
        ))}
      </span>
      <span className="seats-meter__label">{full ? 'Table full' : `${total - taken} open`}</span>
    </div>
  );
}

export function TagList({ tags }: { tags: CampaignTag[] }) {
  if (tags.length === 0) return null;

  return (
    <ul className="tag-list" aria-label="Tags">
      {tags.map((tag) => (
        <li key={tag.id} className="tag" title={tag.description ?? undefined}>
          {tag.name}
        </li>
      ))}
    </ul>
  );
}
