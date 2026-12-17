import type { FormEvent } from 'react';
import { useSearchParams } from 'react-router';
import { browseCampaigns, type CampaignStatus, type CampaignSummary } from '../../api/campaigns';
import { getTags } from '../../api/tags';
import { SeatPips, StatusLabel, TagList } from '../../components/campaign/CampaignBits';
import { Pagination } from '../../components/Pagination';
import { SegmentedControl } from '../../components/SegmentedControl';
import { Sigil } from '../../components/Sigil';
import { Surface } from '../../components/Surface';
import { useQuery } from '../../hooks/useQuery';
import { RADIUS } from '../../theme/shape';
import { plural } from '../../utils/format';
import './BrowseCampaignsPage.css';

const PAGE_SIZE = 20;

type StatusFilter = CampaignStatus | 'any';

const statusOptions: { value: StatusFilter; label: string }[] = [
  { value: 'Recruiting', label: 'Recruiting' },
  { value: 'Active', label: 'In play' },
  { value: 'any', label: 'All' },
];

/**
 * Public campaigns, 20 per page. Search, tag, status and page live in the URL, so the back
 * button and a shared link restore exactly the same list.
 */
export function BrowseCampaignsPage() {
  const [params, setParams] = useSearchParams();

  const search = params.get('search') ?? '';
  const tagId = params.get('tag') ?? '';
  const status = (params.get('status') as StatusFilter | null) ?? 'Recruiting';
  const page = Math.max(1, Number(params.get('page')) || 1);

  const query = {
    search: search || undefined,
    tagId: tagId || undefined,
    status: status === 'any' ? undefined : status,
    page,
    pageSize: PAGE_SIZE,
  };

  const results = useQuery(`browse:${JSON.stringify(query)}`, (signal) => browseCampaigns(query, signal));
  const tags = useQuery('tags', getTags);

  /** Changes filters; any filter change goes back to page 1. */
  function update(changes: Record<string, string | null>, keepPage = false) {
    setParams((current) => {
      const next = new URLSearchParams(current);
      for (const [key, value] of Object.entries(changes)) {
        if (value) next.set(key, value);
        else next.delete(key);
      }
      if (!keepPage) next.delete('page');
      return next;
    });
  }

  function handleSearch(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const value = String(new FormData(event.currentTarget).get('search') ?? '').trim();
    update({ search: value || null });
  }

  function goToPage(next: number) {
    update({ page: next > 1 ? String(next) : null }, true);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  const data = results.data;
  const firstShown = data && data.totalCount > 0 ? (data.page - 1) * data.pageSize + 1 : 0;
  const lastShown = data ? firstShown + data.items.length - 1 : 0;
  const filtered = Boolean(search || tagId || status !== 'Recruiting');

  return (
    <div className="browse">
      <header className="page-head">
        <div>
          <p className="page-kicker">The notice board</p>
          <h1 className="page-title">
            Find a <em>campaign</em>.
          </h1>
          <p className="page-lede">Tables looking for players. Read the pitch, check the seats, and ask to join.</p>
        </div>
      </header>

      <div className="browse__filters">
        {/* key: when the URL changes (back button), the field shows the new search. */}
        <form className="browse__search" role="search" onSubmit={handleSearch} key={search}>
          <label className="visually-hidden" htmlFor="campaign-search">
            Search campaigns by name
          </label>
          <input
            id="campaign-search"
            className="field__input browse__search-input"
            name="search"
            type="search"
            placeholder="Search by name"
            defaultValue={search}
            maxLength={100}
          />
          <button type="submit" className="button button--ghost">
            Search
          </button>
        </form>

        <div className="select-wrap browse__tag">
          <label className="visually-hidden" htmlFor="campaign-tag">
            Tag
          </label>
          <select
            id="campaign-tag"
            className="field__input"
            value={tagId}
            onChange={(e) => update({ tag: e.target.value || null })}
          >
            <option value="">Any tag</option>
            {tags.data?.map((tag) => (
              <option key={tag.id} value={tag.id}>
                {tag.name}
              </option>
            ))}
          </select>
        </div>

        <SegmentedControl
          label="Status"
          options={statusOptions}
          value={status}
          onChange={(value) => update({ status: value === 'Recruiting' ? null : value })}
        />
      </div>

      <div className="browse__summary" aria-live="polite">
        {data && data.totalCount > 0 && (
          <p>
            Showing {firstShown}–{lastShown} of {plural(data.totalCount, 'campaign', 'campaigns')}
          </p>
        )}
        {filtered && (
          <button type="button" className="link browse__clear" onClick={() => setParams(new URLSearchParams())}>
            Clear filters
          </button>
        )}
      </div>

      {results.errors && (
        <div className="form-errors" role="alert">
          {results.errors.map((m) => (
            <p key={m}>{m}</p>
          ))}
          <button type="button" className="link browse__clear" onClick={results.reload}>
            Try again
          </button>
        </div>
      )}

      {!data && results.loading && <LoadingGrid />}

      {data && data.items.length === 0 && !results.loading && (
        <div className="empty-state">
          <Sigil size={56} className="empty-state__mark" />
          <h2 className="empty-state__title">No campaigns match</h2>
          <p className="empty-state__text">
            {filtered
              ? 'Try another name or tag, or look at campaigns that are already in play.'
              : 'No public campaign is recruiting right now. Check back soon.'}
          </p>
        </div>
      )}

      {data && data.items.length > 0 && (
        <>
          <ul className={results.loading ? 'browse__grid browse__grid--stale' : 'browse__grid'} aria-busy={results.loading}>
            {data.items.map((campaign) => (
              <li key={campaign.id}>
                <CampaignCard campaign={campaign} />
              </li>
            ))}
          </ul>

          <Pagination page={data.page} totalPages={data.totalPages} onChange={goToPage} />
        </>
      )}
    </div>
  );
}

function CampaignCard({ campaign }: { campaign: CampaignSummary }) {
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

function LoadingGrid() {
  return (
    <ul className="browse__grid" aria-busy="true" aria-label="Loading campaigns">
      {Array.from({ length: 6 }, (_, i) => (
        <li key={i}>
          <Surface padding={6} radius={RADIUS.lg} tone="raised" className="campaign-card">
            <Surface padding={22} tone="sunken" className="campaign-card__page">
              <span className="placeholder-line" style={{ width: 90 }} />
              <span className="placeholder-line" style={{ width: '60%', height: 22, marginTop: 6 }} />
              <span className="placeholder-line" style={{ width: '90%', marginTop: 14 }} />
              <span className="placeholder-line" style={{ width: '75%' }} />
            </Surface>
            <div className="campaign-card__foot" />
          </Surface>
        </li>
      ))}
    </ul>
  );
}
