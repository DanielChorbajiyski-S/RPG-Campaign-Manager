import { Link, useLocation, useNavigate } from 'react-router';
import { getMyCampaigns, type CampaignStatus, type MyCampaignSummary } from '../../api/campaigns';
import { SeatPips, StatusLabel, TagList } from '../../components/campaign/CampaignBits';
import { Sigil } from '../../components/Sigil';
import { Surface } from '../../components/Surface';
import { useQuery } from '../../hooks/useQuery';
import { RADIUS } from '../../theme/shape';
import { plural } from '../../utils/format';
import type { CampaignCreatedState } from './NewCampaignPage';
import './MyCampaignsPage.css';

const groups: { status: CampaignStatus; title: string }[] = [
  { status: 'Active', title: 'In play' },
  { status: 'Recruiting', title: 'Gathering the party' },
  { status: 'Completed', title: 'Concluded' },
];

/** Home page after login: every campaign the user plays in, grouped by where it stands. */
export function MyCampaignsPage() {
  const { data: campaigns, errors, loading, reload } = useQuery('my-campaigns', getMyCampaigns);
  const location = useLocation();
  const navigate = useNavigate();
  const created = (location.state as CampaignCreatedState | null)?.created;

  const runningCount = campaigns?.filter((c) => c.status !== 'Completed').length ?? 0;

  return (
    <div className="my-campaigns">
      <header className="page-head">
        <div>
          <p className="page-kicker">Your table</p>
          <h1 className="page-title">
            Your <em>campaigns</em>.
          </h1>
          <p className="page-lede">
            {campaigns && campaigns.length > 0
              ? `${plural(runningCount, 'campaign', 'campaigns')} under way. Pick up where the party left off.`
              : 'The campaigns you run or play in gather here.'}
          </p>
        </div>
        <div className="page-actions">
          <Link className="button button--ghost button--lg" to="/campaigns/browse">
            Find a campaign
          </Link>
          <Link className="button button--accent button--lg" to="/campaigns/new">
            Start a campaign
          </Link>
        </div>
      </header>

      {created && (
        <div className="page-notice" role="status">
          <p>
            <strong>{created.name}</strong> is open.{' '}
            {created.isPublic
              ? 'It is on the notice board now, and you will be told when players apply.'
              : 'It is invitation only: invite players to fill its seats.'}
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
        <div className="form-errors my-campaigns__errors" role="alert">
          {errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
          <button type="button" className="link my-campaigns__retry" onClick={reload}>
            Try again
          </button>
        </div>
      )}

      {loading && !campaigns && <LoadingRows />}

      {campaigns && campaigns.length === 0 && (
        <div className="empty-state my-campaigns__empty">
          <Sigil size={56} className="empty-state__mark" />
          <h2 className="empty-state__title">No campaigns yet</h2>
          <p className="empty-state__text">
            Start a table of your own, find one that is looking for players, or wait for a game master to invite you.
          </p>
          <div className="page-actions">
            <Link className="button button--accent" to="/campaigns/new">
              Start a campaign
            </Link>
            <Link className="button button--ghost" to="/campaigns/browse">
              Browse campaigns
            </Link>
          </div>
        </div>
      )}

      {campaigns &&
        groups.map(({ status, title }) => {
          const inGroup = campaigns.filter((c) => c.status === status);
          if (inGroup.length === 0) return null;

          return (
            <section key={status} className="campaign-group" aria-labelledby={`group-${status}`}>
              <h2 id={`group-${status}`} className="campaign-group__title">
                {title}
                <span className="campaign-group__count">{inGroup.length}</span>
              </h2>
              <ul className="campaign-rows">
                {inGroup.map((campaign) => (
                  <li key={campaign.id}>
                    <CampaignRow campaign={campaign} />
                  </li>
                ))}
              </ul>
            </section>
          );
        })}
    </div>
  );
}

function CampaignRow({ campaign }: { campaign: MyCampaignSummary }) {
  const isGm = campaign.myRole === 'GM';

  return (
    <Surface padding={6} radius={RADIUS.lg} tone="raised" className="campaign-row">
      <Surface padding={24} tone="sunken" className="campaign-row__main">
        <div className="campaign-row__meta">
          <StatusLabel status={campaign.status} />
          {!campaign.isPublic && <span className="campaign-row__private">Private</span>}
        </div>
        <h3 className="campaign-row__name">{campaign.name}</h3>
        <p className="campaign-row__you">
          You play <strong>{campaign.myCharacterName}</strong>
          {isGm && <span className="campaign-row__role">Game master</span>}
        </p>
        {campaign.description && <p className="campaign-row__description">{campaign.description}</p>}
        <TagList tags={campaign.tags} />
      </Surface>

      <div className="campaign-row__side">
        <SeatPips taken={campaign.playerCount} total={campaign.maxPlayers} />
        {!isGm && campaign.creatorDisplayName && (
          <p className="campaign-row__gm">Run by {campaign.creatorDisplayName}</p>
        )}
      </div>
    </Surface>
  );
}

function LoadingRows() {
  return (
    <ul className="campaign-rows campaign-rows--loading" aria-busy="true" aria-label="Loading your campaigns">
      {[0, 1, 2].map((i) => (
        <li key={i}>
          <Surface padding={6} radius={RADIUS.lg} tone="raised" className="campaign-row">
            <Surface padding={24} tone="sunken" className="campaign-row__main">
              <span className="placeholder-line" style={{ width: 90 }} />
              <span className="placeholder-line" style={{ width: '45%', height: 22, marginTop: 14 }} />
              <span className="placeholder-line" style={{ width: '70%', marginTop: 16 }} />
            </Surface>
            <div className="campaign-row__side" />
          </Surface>
        </li>
      ))}
    </ul>
  );
}
