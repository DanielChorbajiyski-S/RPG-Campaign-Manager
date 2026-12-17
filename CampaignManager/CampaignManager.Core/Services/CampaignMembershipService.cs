using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignMembershipService : ICampaignMembershipService
    {
        private readonly ApplicationDbContext context;
        private readonly ICampaignMemberSnapshotService snapshotService;

        public CampaignMembershipService(ApplicationDbContext context, ICampaignMemberSnapshotService snapshotService)
        {
            this.context = context;
            this.snapshotService = snapshotService;
        }

        public async Task<bool> IsGmAsync(string campaignId, string userId)
        {
            return await context.CampaignMembers
                .AnyAsync(m => m.CampaignId == campaignId
                    && m.UserId == userId
                    && m.Role == CampaignMemberRole.GM
                    && m.Status == CampaignMemberStatus.Active);
        }

        public async Task<bool> IsActiveMemberAsync(string campaignId, string userId)
        {
            return await context.CampaignMembers
                .AnyAsync(m => m.CampaignId == campaignId
                    && m.UserId == userId
                    && m.Status == CampaignMemberStatus.Active);
        }

        public async Task<List<string>> GetGmUserIdsAsync(string campaignId)
        {
            return await context.CampaignMembers
                .Where(m => m.CampaignId == campaignId
                    && m.Role == CampaignMemberRole.GM
                    && m.Status == CampaignMemberStatus.Active
                    && m.UserId != null)
                .Select(m => m.UserId!)
                .ToListAsync();
        }

        public async Task<int> CountActiveMembersAsync(string campaignId)
        {
            return await context.CampaignMembers
                .CountAsync(m => m.CampaignId == campaignId && m.Status == CampaignMemberStatus.Active);
        }

        public async Task<ServiceResult> AddPlayerAsync(string campaignId, string userId, string characterId)
        {
            if (context.Database.CurrentTransaction == null)
            {
                throw new InvalidOperationException($"{nameof(AddPlayerAsync)} must run inside a transaction.");
            }

            // A no-op UPDATE takes an exclusive lock on the campaign row, held until commit/rollback.
            // A second join to the same campaign waits here and then sees the first one's member.
            int locked = await context.Campaigns
                .Where(c => c.Id == campaignId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.MaxPlayers, c => c.MaxPlayers));

            if (locked == 0)
            {
                return ServiceResult.NotFound("Campaign not found.");
            }

            var campaign = await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => new { c.Status, c.MaxPlayers })
                .FirstAsync();

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict("This campaign is completed.");
            }

            if (await IsActiveMemberAsync(campaignId, userId))
            {
                return ServiceResult.Conflict("This user is already a member of the campaign.");
            }

            if (await CountActiveMembersAsync(campaignId) >= campaign.MaxPlayers)
            {
                return ServiceResult.Conflict("The campaign is full.");
            }

            bool ownsCharacter = await context.Characters
                .AnyAsync(c => c.Id == characterId && c.UserId == userId);

            if (!ownsCharacter)
            {
                return ServiceResult.Invalid("The character does not belong to this user.");
            }

            // Rejoining keeps one row per user and campaign, so the history stays readable.
            CampaignMember? member = await context.CampaignMembers
                .Where(m => m.CampaignId == campaignId && m.UserId == userId)
                .OrderByDescending(m => m.JoinedAt)
                .FirstOrDefaultAsync();

            if (member == null)
            {
                member = new CampaignMember { CampaignId = campaignId };
                context.CampaignMembers.Add(member);
            }

            member.Role = CampaignMemberRole.Player;
            member.Status = CampaignMemberStatus.Active;
            member.JoinedAt = DateTime.UtcNow;
            member.LeftAt = null;

            // Ownership was checked above, so the character exists.
            await snapshotService.ApplySnapshotAsync(member, characterId);

            return ServiceResult.Success();
        }
    }
}
