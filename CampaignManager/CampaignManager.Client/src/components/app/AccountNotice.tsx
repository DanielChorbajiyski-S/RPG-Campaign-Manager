import { longDate } from '../../utils/format';

const DELETION_GRACE_DAYS = 30;

/** Shown instead of every signed-in page while the account waits for deletion. */
export function DeletionNotice({ requestedAt }: { requestedAt: string }) {
  const deletionDate = new Date(requestedAt);
  deletionDate.setDate(deletionDate.getDate() + DELETION_GRACE_DAYS);

  return (
    <section className="notice-page">
      <p className="page-kicker">Account</p>
      <h1 className="page-title">
        Your account is <em>closing</em>.
      </h1>
      <p className="page-lede">
        It will be deleted on {longDate(deletionDate.toISOString())}. Until then you can't play or manage campaigns.
      </p>
    </section>
  );
}

/** Shown instead of the game pages to admin accounts, which don't play. */
export function AdminNotice() {
  return (
    <section className="notice-page">
      <p className="page-kicker">Administrator</p>
      <h1 className="page-title">
        This account keeps the <em>rules</em>, not a seat.
      </h1>
      <p className="page-lede">
        Admin accounts manage archetypes, tags and items and don't join campaigns. The admin tools will appear here.
      </p>
    </section>
  );
}
