using CampaignManager.Core.DTOs.Applications;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignApplicationService : ICampaignApplicationService
    {
        private const string CampaignNotFound = "Campaign not found.";
        private const string ApplicationNotFound = "Application not found.";
        private const string NotGm = "Only the campaign's GM can do this.";

        private readonly ApplicationDbContext context;
        private readonly ICampaignMembershipService membershipService;
        private readonly INotificationService notificationService;

        public CampaignApplicationService(
            ApplicationDbContext context,
            ICampaignMembershipService membershipService,
            INotificationService notificationService)
        {
            this.context = context;
            this.membershipService = membershipService;
            this.notificationService = notificationService;
        }

        public async Task<ServiceResult<CampaignApplicationDto>> ApplyAsync(
            string campaignId, CampaignApplicationInputDto dto, string userId)
        {
            var campaign = await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => new { c.Name, c.IsPublic, c.Status, c.MaxPlayers })
                .FirstOrDefaultAsync();

            // Private campaigns are joined by invitation only, and stay invisible to outsiders.
            if (campaign == null || !campaign.IsPublic)
            {
                return ServiceResult<CampaignApplicationDto>.NotFound(CampaignNotFound);
            }

            if (campaign.Status != CampaignStatus.Recruiting)
            {
                return ServiceResult<CampaignApplicationDto>.Conflict("This campaign is not recruiting.");
            }

            if (await membershipService.IsActiveMemberAsync(campaignId, userId))
            {
                return ServiceResult<CampaignApplicationDto>.Conflict("You are already a member of this campaign.");
            }

            bool alreadyApplied = await context.CampaignApplications
                .AnyAsync(a => a.CampaignId == campaignId && a.UserId == userId);

            if (alreadyApplied)
            {
                return ServiceResult<CampaignApplicationDto>.Conflict("You have already applied to this campaign.");
            }

            if (await membershipService.CountActiveMembersAsync(campaignId) >= campaign.MaxPlayers)
            {
                return ServiceResult<CampaignApplicationDto>.Conflict("The campaign is full.");
            }

            var character = await context.Characters
                .Where(c => c.Id == dto.CharacterId && c.UserId == userId)
                .Select(c => new { c.Name, ApplicantName = c.User.DisplayName })
                .FirstOrDefaultAsync();

            if (character == null)
            {
                return ServiceResult<CampaignApplicationDto>.Invalid("Choose one of your characters.");
            }

            CampaignApplication application = new CampaignApplication
            {
                CampaignId = campaignId,
                UserId = userId,
                CharacterId = dto.CharacterId,
                Message = string.IsNullOrWhiteSpace(dto.Message) ? null : dto.Message.Trim()
            };

            context.CampaignApplications.Add(application);

            foreach (string gmId in await membershipService.GetGmUserIdsAsync(campaignId))
            {
                notificationService.Add(gmId,
                    $"{character.ApplicantName} applied to join {campaign.Name} with {character.Name}.");
            }

            await context.SaveChangesAsync();

            CampaignApplicationDto created = await ToDtos(context.CampaignApplications.Where(a => a.Id == application.Id))
                .FirstAsync();

            return ServiceResult<CampaignApplicationDto>.Success(created);
        }

        public async Task<List<CampaignApplicationDto>> GetMineAsync(string userId)
        {
            return await ToDtos(context.CampaignApplications
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.AppliedAt))
                .ToListAsync();
        }

        public async Task<ServiceResult<List<CampaignApplicationDto>>> GetForCampaignAsync(string campaignId, string userId)
        {
            if (!await membershipService.IsGmAsync(campaignId, userId))
            {
                return ServiceResult<List<CampaignApplicationDto>>.Forbidden(NotGm);
            }

            List<CampaignApplicationDto> applications = await ToDtos(context.CampaignApplications
                    .Where(a => a.CampaignId == campaignId)
                    .OrderBy(a => a.AppliedAt))
                .ToListAsync();

            return ServiceResult<List<CampaignApplicationDto>>.Success(applications);
        }

        public async Task<ServiceResult> AcceptAsync(string applicationId, string userId)
        {
            CampaignApplication? application = await context.CampaignApplications.FindAsync(applicationId);

            if (application == null)
            {
                return ServiceResult.NotFound(ApplicationNotFound);
            }

            if (!await membershipService.IsGmAsync(application.CampaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            string campaignName = await GetCampaignNameAsync(application.CampaignId);

            await using var transaction = await context.Database.BeginTransactionAsync();

            ServiceResult joined = await membershipService.AddPlayerAsync(
                application.CampaignId, application.UserId, application.CharacterId);

            if (!joined.Succeeded)
            {
                // Disposing the transaction rolls it back.
                return joined;
            }

            context.CampaignApplications.Remove(application);

            // Once in, any invitation to the same campaign is pointless.
            await context.CampaignInvitations
                .Where(i => i.CampaignId == application.CampaignId && i.InvitedUserId == application.UserId)
                .ExecuteDeleteAsync();

            notificationService.Add(application.UserId, $"Your application to {campaignName} was accepted.");

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RejectAsync(string applicationId, string userId)
        {
            CampaignApplication? application = await context.CampaignApplications.FindAsync(applicationId);

            if (application == null)
            {
                return ServiceResult.NotFound(ApplicationNotFound);
            }

            if (!await membershipService.IsGmAsync(application.CampaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            string campaignName = await GetCampaignNameAsync(application.CampaignId);

            context.CampaignApplications.Remove(application);
            notificationService.Add(application.UserId, $"Your application to {campaignName} was declined.");

            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> WithdrawAsync(string applicationId, string userId)
        {
            int deleted = await context.CampaignApplications
                .Where(a => a.Id == applicationId && a.UserId == userId)
                .ExecuteDeleteAsync();

            return deleted == 0 ? ServiceResult.NotFound(ApplicationNotFound) : ServiceResult.Success();
        }

        private async Task<string> GetCampaignNameAsync(string campaignId)
        {
            return await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => c.Name)
                .FirstAsync();
        }

        private static IQueryable<CampaignApplicationDto> ToDtos(IQueryable<CampaignApplication> applications)
        {
            return applications
                .AsNoTracking()
                .Select(a => new CampaignApplicationDto
                {
                    Id = a.Id,
                    CampaignId = a.CampaignId,
                    CampaignName = a.Campaign.Name,
                    UserId = a.UserId,
                    UserDisplayName = a.User.DisplayName,
                    CharacterId = a.CharacterId,
                    CharacterName = a.Character.Name,
                    ArchetypeName = a.Character.Archetype.Name,
                    CharacterLevel = a.Character.Level,
                    Message = a.Message,
                    AppliedAt = a.AppliedAt
                });
        }
    }
}
