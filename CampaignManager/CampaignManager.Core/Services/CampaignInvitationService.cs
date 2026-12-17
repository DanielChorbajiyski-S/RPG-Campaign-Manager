using CampaignManager.Core.DTOs.Invitations;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignInvitationService : ICampaignInvitationService
    {
        private const string CampaignNotFound = "Campaign not found.";
        private const string InvitationNotFound = "Invitation not found.";
        private const string NotGm = "Only the campaign's GM can do this.";

        private readonly ApplicationDbContext context;
        private readonly ICampaignMembershipService membershipService;
        private readonly INotificationService notificationService;

        public CampaignInvitationService(
            ApplicationDbContext context,
            ICampaignMembershipService membershipService,
            INotificationService notificationService)
        {
            this.context = context;
            this.membershipService = membershipService;
            this.notificationService = notificationService;
        }

        public async Task<ServiceResult<CampaignInvitationDto>> InviteAsync(
            string campaignId, CampaignInvitationInputDto dto, string userId)
        {
            var campaign = await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => new { c.Name, c.Status, c.MaxPlayers })
                .FirstOrDefaultAsync();

            if (campaign == null)
            {
                return ServiceResult<CampaignInvitationDto>.NotFound(CampaignNotFound);
            }

            if (!await membershipService.IsGmAsync(campaignId, userId))
            {
                return ServiceResult<CampaignInvitationDto>.Forbidden(NotGm);
            }

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult<CampaignInvitationDto>.Conflict("This campaign is completed.");
            }

            if (dto.InvitedUserId == userId)
            {
                return ServiceResult<CampaignInvitationDto>.Invalid("You cannot invite yourself.");
            }

            DateTime now = DateTime.UtcNow;

            if (dto.ExpiresAt.HasValue && dto.ExpiresAt.Value.ToUniversalTime() <= now)
            {
                return ServiceResult<CampaignInvitationDto>.Invalid("The expiry date must be in the future.");
            }

            // Accounts waiting for deletion are treated as gone.
            bool userExists = await context.Users
                .AnyAsync(u => u.Id == dto.InvitedUserId && u.DeletionRequestedAt == null);

            if (!userExists)
            {
                return ServiceResult<CampaignInvitationDto>.NotFound("User not found.");
            }

            if (await membershipService.IsActiveMemberAsync(campaignId, dto.InvitedUserId))
            {
                return ServiceResult<CampaignInvitationDto>.Conflict("This user is already a member of the campaign.");
            }

            if (await membershipService.CountActiveMembersAsync(campaignId) >= campaign.MaxPlayers)
            {
                return ServiceResult<CampaignInvitationDto>.Conflict("The campaign is full.");
            }

            CampaignInvitation? existing = await context.CampaignInvitations
                .FirstOrDefaultAsync(i => i.CampaignId == campaignId && i.InvitedUserId == dto.InvitedUserId);

            if (existing != null)
            {
                if (!IsExpired(existing, now))
                {
                    return ServiceResult<CampaignInvitationDto>.Conflict("This user already has an invitation to the campaign.");
                }

                // An expired one is replaced by the new invitation.
                context.CampaignInvitations.Remove(existing);
            }

            CampaignInvitation invitation = new CampaignInvitation
            {
                CampaignId = campaignId,
                InvitedUserId = dto.InvitedUserId,
                InvitedByUserId = userId,
                ExpiresAt = dto.ExpiresAt?.ToUniversalTime()
            };

            context.CampaignInvitations.Add(invitation);

            string inviterName = await GetDisplayNameAsync(userId);
            notificationService.Add(dto.InvitedUserId, $"{inviterName} invited you to join {campaign.Name}.");

            await context.SaveChangesAsync();

            CampaignInvitationDto created = await ToDtos(context.CampaignInvitations.Where(i => i.Id == invitation.Id))
                .FirstAsync();

            return ServiceResult<CampaignInvitationDto>.Success(created);
        }

        public async Task<List<CampaignInvitationDto>> GetMineAsync(string userId)
        {
            DateTime now = DateTime.UtcNow;

            return await ToDtos(context.CampaignInvitations
                    .Where(i => i.InvitedUserId == userId && (i.ExpiresAt == null || i.ExpiresAt > now))
                    .OrderByDescending(i => i.CreatedAt))
                .ToListAsync();
        }

        public async Task<ServiceResult<List<CampaignInvitationDto>>> GetForCampaignAsync(string campaignId, string userId)
        {
            if (!await membershipService.IsGmAsync(campaignId, userId))
            {
                return ServiceResult<List<CampaignInvitationDto>>.Forbidden(NotGm);
            }

            DateTime now = DateTime.UtcNow;

            List<CampaignInvitationDto> invitations = await ToDtos(context.CampaignInvitations
                    .Where(i => i.CampaignId == campaignId && (i.ExpiresAt == null || i.ExpiresAt > now))
                    .OrderByDescending(i => i.CreatedAt))
                .ToListAsync();

            return ServiceResult<List<CampaignInvitationDto>>.Success(invitations);
        }

        public async Task<ServiceResult> AcceptAsync(string invitationId, AcceptInvitationDto dto, string userId)
        {
            CampaignInvitation? invitation = await context.CampaignInvitations
                .FirstOrDefaultAsync(i => i.Id == invitationId && i.InvitedUserId == userId);

            if (invitation == null)
            {
                return ServiceResult.NotFound(InvitationNotFound);
            }

            if (IsExpired(invitation, DateTime.UtcNow))
            {
                context.CampaignInvitations.Remove(invitation);
                await context.SaveChangesAsync();

                return ServiceResult.Conflict("This invitation has expired.");
            }

            string campaignName = await GetCampaignNameAsync(invitation.CampaignId);
            string inviteeName = await GetDisplayNameAsync(userId);

            await using var transaction = await context.Database.BeginTransactionAsync();

            ServiceResult joined = await membershipService.AddPlayerAsync(invitation.CampaignId, userId, dto.CharacterId);

            if (!joined.Succeeded)
            {
                // Disposing the transaction rolls it back; the invitation stays so the user can retry.
                return joined;
            }

            context.CampaignInvitations.Remove(invitation);

            // Once in, an open application to the same campaign is pointless.
            await context.CampaignApplications
                .Where(a => a.CampaignId == invitation.CampaignId && a.UserId == userId)
                .ExecuteDeleteAsync();

            notificationService.Add(invitation.InvitedByUserId,
                $"{inviteeName} accepted your invitation to {campaignName}.");

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeclineAsync(string invitationId, string userId)
        {
            CampaignInvitation? invitation = await context.CampaignInvitations
                .FirstOrDefaultAsync(i => i.Id == invitationId && i.InvitedUserId == userId);

            if (invitation == null)
            {
                return ServiceResult.NotFound(InvitationNotFound);
            }

            context.CampaignInvitations.Remove(invitation);

            // No need to tell the GM about an invitation that had already expired.
            if (!IsExpired(invitation, DateTime.UtcNow))
            {
                string campaignName = await GetCampaignNameAsync(invitation.CampaignId);
                string inviteeName = await GetDisplayNameAsync(userId);

                notificationService.Add(invitation.InvitedByUserId,
                    $"{inviteeName} declined your invitation to {campaignName}.");
            }

            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> CancelAsync(string invitationId, string userId)
        {
            CampaignInvitation? invitation = await context.CampaignInvitations.FindAsync(invitationId);

            if (invitation == null)
            {
                return ServiceResult.NotFound(InvitationNotFound);
            }

            if (!await membershipService.IsGmAsync(invitation.CampaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            context.CampaignInvitations.Remove(invitation);
            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        private static bool IsExpired(CampaignInvitation invitation, DateTime now) =>
            invitation.ExpiresAt.HasValue && invitation.ExpiresAt.Value <= now;

        private async Task<string> GetCampaignNameAsync(string campaignId)
        {
            return await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => c.Name)
                .FirstAsync();
        }

        private async Task<string> GetDisplayNameAsync(string userId)
        {
            return await context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.DisplayName)
                .FirstAsync();
        }

        private static IQueryable<CampaignInvitationDto> ToDtos(IQueryable<CampaignInvitation> invitations)
        {
            return invitations
                .AsNoTracking()
                .Select(i => new CampaignInvitationDto
                {
                    Id = i.Id,
                    CampaignId = i.CampaignId,
                    CampaignName = i.Campaign.Name,
                    InvitedUserId = i.InvitedUserId,
                    InvitedUserDisplayName = i.InvitedUser.DisplayName,
                    InvitedByUserId = i.InvitedByUserId,
                    InvitedByDisplayName = i.InvitedByUser.DisplayName,
                    CreatedAt = i.CreatedAt,
                    ExpiresAt = i.ExpiresAt
                });
        }
    }
}
