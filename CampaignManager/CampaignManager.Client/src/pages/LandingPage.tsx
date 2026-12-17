import { Link } from 'react-router';
import { Sigil } from '../components/Sigil';
import { Surface } from '../components/Surface';
import { TopBar } from '../components/TopBar';
import { RADIUS } from '../theme/shape';
import './LandingPage.css';

const party = [
  { player: 'Selene', character: 'Game Master', detail: null },
  { player: 'Maren', character: 'Ilsa Varrow', detail: 'Hedge Witch · Lv 6' },
  { player: 'Jonas', character: 'Corvin Dusk', detail: 'Rogue · Lv 5' },
];

const features = [
  {
    numeral: 'I',
    title: 'Campaigns',
    text: 'Start a campaign for any system. Tag it, set how many players it takes, and move it from recruiting to active to completed.',
  },
  {
    numeral: 'II',
    title: 'The party',
    text: 'Players apply, or the game master invites them. When someone leaves, the record of who they played stays with the campaign.',
  },
  {
    numeral: 'III',
    title: 'Characters',
    text: 'Archetype, level, experience and stats for every character, with an inventory where equipped items add their bonuses.',
  },
  {
    numeral: 'IV',
    title: 'Between sessions',
    text: 'Assign tasks to party members, keep a shared journal, and talk in the campaign chat until the next game night.',
  },
];

export function LandingPage() {
  return (
    <div className="landing">
      <TopBar>
        <Link className="link" to="/login">
          Log in
        </Link>
        <Link className="button button--accent" to="/register">
          Create an account
        </Link>
      </TopBar>

      <main>
        <section className="hero">
          <Sigil size={720} strokeWidth={0.4} className="hero__backdrop" />

          <div className="hero__copy">
            <p className="hero__kicker">For game masters and the people at their table</p>
            <h1 className="hero__title">
              Every campaign deserves a <em>chronicle</em>.
            </h1>
            <p className="hero__lede">
              Gather a party, keep track of who plays whom, and look after your characters between sessions.
              It works with any tabletop system.
            </p>
            <div className="hero__cta">
              <Link className="button button--accent button--lg" to="/register">
                Start your first campaign
              </Link>
              <Link className="button button--ghost button--lg" to="/login">
                I already have an account
              </Link>
            </div>
          </div>

          {/* A static example of the app, not a working form. inert keeps it out of tab order and clicks. */}
          <figure className="hero__preview" inert>
            {/* Concentric panels: every nested Surface calculates its own radius. */}
            <Surface padding={8} radius={RADIUS.lg} tone="raised" className="ledger">
              <Surface padding={22} tone="sunken" className="ledger__page">
                <div className="ledger__head">
                  <div>
                    <span className="status">
                      <span className="status__dot" /> Recruiting
                    </span>
                    <h2 className="ledger__title">The Ashen Crown</h2>
                    <p className="ledger__tags">Dark fantasy · Mystery · Weekly</p>
                  </div>
                  <p className="seats">
                    <span className="seats__count">3/4</span>
                    <span className="seats__label">players</span>
                  </p>
                </div>

                <ul className="party">
                  {party.map((m) => (
                    <li key={m.player} className="party__row">
                      <span className="party__initial" aria-hidden="true">
                        {m.character.charAt(0)}
                      </span>
                      <span className="party__who">
                        <span className="party__character">{m.character}</span>
                        <span className="party__detail">{m.detail ?? 'Runs the table'}</span>
                      </span>
                      <span className="party__player">{m.player}</span>
                    </li>
                  ))}
                </ul>
              </Surface>

              <Surface padding={16} tone="inset" className="ledger__request">
                <p className="request__text">
                  <strong>Tomas</strong> applied to join as <strong>Brother Aldric</strong>, Cleric
                </p>
                <span className="request__state">Awaiting the GM</span>
              </Surface>
            </Surface>
            <figcaption className="hero__caption">An example campaign, as its game master sees it.</figcaption>
          </figure>
        </section>

        <section className="features" aria-labelledby="features-title">
          <h2 id="features-title" className="section-title">
            What it keeps for you
          </h2>
          <ol className="features__list">
            {features.map((f) => (
              <li key={f.numeral} className="feature">
                <span className="feature__numeral">{f.numeral}</span>
                <h3 className="feature__title">{f.title}</h3>
                <p className="feature__text">{f.text}</p>
              </li>
            ))}
          </ol>
        </section>

        <section className="scope">
          <p className="scope__text">
            No dice roller, no combat tracker, no rules engine. <span>Your table runs the game.</span> This keeps
            the records.
          </p>
        </section>
      </main>

      <footer className="footer">
        <span>Campaign Manager</span>
        <span className="footer__note">
          You can delete your account at any time. You have 30 days to change your mind.
        </span>
      </footer>
    </div>
  );
}
