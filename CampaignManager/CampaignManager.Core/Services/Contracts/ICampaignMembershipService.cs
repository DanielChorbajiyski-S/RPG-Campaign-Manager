using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    // Membership checks and the one way a player enters a campaign (used by applications and invitations).
    public interface ICampaignMembershipService
    {
        Task<bool> IsGmAsync(string campaignId, string userId);

        Task<bool> IsActiveMemberAsync(string campaignId, string userId);

        // User ids of the campaign's active GMs, to notify them.
        Task<List<string>> GetGmUserIdsAsync(string campaignId);

        // Active members, GM included (the GM plays too).
        Task<int> CountActiveMembersAsync(string campaignId);

        // Must be called inside a transaction; the caller saves and commits.
        // Locks the campaign row until the transaction ends, so two joins at the same time
        // cannot both take the last free place. Then re-checks status, capacity and existing
        // membership and stages the player: a former member (Left/Kicked) gets their old row
        // reactivated, anyone else a new one. Snapshots are taken from the character now.
        Task<ServiceResult> AddPlayerAsync(string campaignId, string userId, string characterId);
    }
}
