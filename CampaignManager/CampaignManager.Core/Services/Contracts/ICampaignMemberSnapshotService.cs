using CampaignManager.Infrastructure.Data.Models;

namespace CampaignManager.Core.Services.Contracts
{
    // One place that copies a character into a CampaignMember, used for the GM on campaign
    // creation and later for players joining through applications/invitations (and rejoining).
    public interface ICampaignMemberSnapshotService
    {
        // Sets CharacterId, UserId (the character's owner) and every snapshot field from the
        // character as it is now. Does not save. Returns false when the character does not exist.
        Task<bool> ApplySnapshotAsync(CampaignMember member, string characterId);
    }
}
