import type { CampaignSummary } from '../../api/campaigns';
import { RADIUS } from '../../theme/shape';
import { Surface } from '../Surface';
import { SeatPips, StatusLabel, TagList } from './CampaignBits';
import './CampaignCard.css';

/** A campaign as it appears on the notice board: pitch on a sunken page, seats in the frame below. */
export function CampaignCard({ campaign }: { campaign: CampaignSummary }) {
  return (
    <Surface padding={6} radius={RADIUS.lg} tone="raised" className="campaign-card">
      <Surface padding={22} tone="sunken" className="campaign-card__page">
        <StatusLabel status={campaign.status} />
        <h2 className="campaign-card__name">{campaign.name}</h2>
        {campaign.creatorDisplayName && <p className="campaign-card__gm">Run by {campaign.creatorDisplayName}</p>}
        <p className="campaign-card__description">
          {campaign.description || <span className="campaign-card__no-pitch">No pitch written yet.</span>}
        </p>
        <TagList tags={campaign.tags} />
      </Surface>

      <div className="campaign-card__foot">
        <SeatPips taken={campaign.playerCount} total={campaign.maxPlayers} />
      </div>
    </Surface>
  );
}
