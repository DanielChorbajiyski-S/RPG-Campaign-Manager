using CampaignManager.Core.DTOs.Campaigns;
using CampaignManager.Core.DTOs.Common;
using CampaignManager.Core.DTOs.Members;
using CampaignManager.Core.DTOs.Tags;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignService : ICampaignService
    {
        private const string CampaignNotFound = "Campaign not found.";
        private const string NotGm = "Only the campaign's GM can do this.";
        private const string CampaignCompleted = "This campaign is completed and can no longer be changed.";

        // Upper bound for one page of the public list, whatever the client asks for.
        private const int MaxPageSize = 50;

        private readonly ApplicationDbContext context;
        private readonly ICampaignMemberSnapshotService snapshotService;

        public CampaignService(ApplicationDbContext context, ICampaignMemberSnapshotService snapshotService)
        {
            this.context = context;
            this.snapshotService = snapshotService;
        }

        public async Task<PagedResult<CampaignSummaryDto>> GetPublicAsync(
            string? search, string? tagId, CampaignStatus? status, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            IQueryable<Campaign> campaigns = context.Campaigns
                .AsNoTracking()
                .Where(c => c.IsPublic);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                campaigns = campaigns.Where(c => c.Name.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(tagId))
            {
                campaigns = campaigns.Where(c => context.campaignTagAssignments
                    .Any(a => a.CampaignId == c.Id && a.CampaignTagId == tagId));
            }

            if (status.HasValue)
            {
                campaigns = campaigns.Where(c => c.Status == status.Value);
            }

            int totalCount = await campaigns.CountAsync();

            // Id as tie-breaker: without a unique order, rows could repeat or vanish between pages.
            List<CampaignSummaryDto> items = await ToSummaries(campaigns
                    .OrderByDescending(c => c.CreatedAt)
                    .ThenBy(c => c.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize))
                .ToListAsync();

            return new PagedResult<CampaignSummaryDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<List<MyCampaignSummaryDto>> GetMineAsync(string userId)
        {
            var memberships = await context.CampaignMembers
                .AsNoTracking()
                .Where(m => m.UserId == userId && m.Status == CampaignMemberStatus.Active)
                .Select(m => new { m.CampaignId, m.Role, m.CharacterNameSnapshot })
                .ToListAsync();

            List<string> campaignIds = memberships.Select(m => m.CampaignId).ToList();

            List<CampaignSummaryDto> summaries = await ToSummaries(context.Campaigns
                    .AsNoTracking()
                    .Where(c => campaignIds.Contains(c.Id)))
                .ToListAsync();

            // Running games first, then recruiting, then finished; newest first within each.
            return summaries
                .Join(memberships, s => s.Id, m => m.CampaignId, (s, m) => new MyCampaignSummaryDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    Status = s.Status,
                    IsPublic = s.IsPublic,
                    MaxPlayers = s.MaxPlayers,
                    PlayerCount = s.PlayerCount,
                    CreatorDisplayName = s.CreatorDisplayName,
                    CreatedAt = s.CreatedAt,
                    Tags = s.Tags,
                    MyRole = m.Role,
                    MyCharacterName = m.CharacterNameSnapshot
                })
                .OrderBy(s => StatusOrder(s.Status))
                .ThenByDescending(s => s.CreatedAt)
                .ToList();
        }

        private static int StatusOrder(CampaignStatus status) => status switch
        {
            CampaignStatus.Active => 0,
            CampaignStatus.Recruiting => 1,
            _ => 2
        };

        public async Task<ServiceResult<CampaignDetailsDto>> GetDetailsAsync(string campaignId, string userId)
        {
            CampaignDetailsDto? details = await context.Campaigns
                .AsNoTracking()
                .Where(c => c.Id == campaignId)
                .Select(c => new CampaignDetailsDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IsPublic = c.IsPublic,
                    MaxPlayers = c.MaxPlayers,
                    Status = c.Status,
                    CreatorId = c.CreatorId,
                    CreatorDisplayName = c.Creator != null ? c.Creator.DisplayName : null,
                    CreatedAt = c.CreatedAt,
                    CompletedAt = c.CompletedAt
                })
                .FirstOrDefaultAsync();

            if (details == null)
            {
                return ServiceResult<CampaignDetailsDto>.NotFound(CampaignNotFound);
            }

            if (!details.IsPublic && await GetActiveMemberAsync(campaignId, userId) == null)
            {
                // Same answer as a missing campaign, so private campaigns can't be discovered by id.
                return ServiceResult<CampaignDetailsDto>.NotFound(CampaignNotFound);
            }

            details.Tags = await GetTagsAsync(campaignId);

            // Built from snapshots: former members and deleted users/characters still show up.
            details.Members = await context.CampaignMembers
                .AsNoTracking()
                .Where(m => m.CampaignId == campaignId)
                .OrderBy(m => m.Status)
                .ThenByDescending(m => m.Role)
                .ThenBy(m => m.JoinedAt)
                .Select(m => new CampaignMemberDto
                {
                    Id = m.Id,
                    UserId = m.UserId,
                    CharacterId = m.CharacterId,
                    UsernameSnapshot = m.UsernameSnapshot,
                    CharacterNameSnapshot = m.CharacterNameSnapshot,
                    ArchetypeSnapshot = m.ArchetypeSnapshot,
                    LevelSnapshot = m.LevelSnapshot,
                    AttributesSnapshot = m.AttributesSnapshot,
                    Role = m.Role,
                    Status = m.Status,
                    JoinedAt = m.JoinedAt,
                    LeftAt = m.LeftAt
                })
                .ToListAsync();

            return ServiceResult<CampaignDetailsDto>.Success(details);
        }

        public async Task<ServiceResult<CampaignDetailsDto>> CreateAsync(CampaignCreateDto dto, string userId)
        {
            bool ownsCharacter = await context.Characters
                .AnyAsync(c => c.Id == dto.CharacterId && c.UserId == userId);

            if (!ownsCharacter)
            {
                return ServiceResult<CampaignDetailsDto>.Invalid("Choose one of your characters to play in the campaign.");
            }

            List<string> tagIds = dto.TagIds.Distinct().ToList();

            string? tagError = await ValidateNewTagsAsync(tagIds);
            if (tagError != null)
            {
                return ServiceResult<CampaignDetailsDto>.Invalid(tagError);
            }

            Campaign campaign = new Campaign
            {
                CreatorId = userId,
                Name = dto.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                IsPublic = dto.IsPublic,
                MaxPlayers = dto.MaxPlayers,
                Status = CampaignStatus.Recruiting
            };

            CampaignMember gm = new CampaignMember
            {
                CampaignId = campaign.Id,
                Role = CampaignMemberRole.GM,
                Status = CampaignMemberStatus.Active
            };

            // Ownership was checked above, so the character exists.
            await snapshotService.ApplySnapshotAsync(gm, dto.CharacterId);

            context.Campaigns.Add(campaign);
            context.CampaignMembers.Add(gm);
            context.campaignTagAssignments.AddRange(tagIds.Select(tagId => new CampaignTagAssignment
            {
                CampaignId = campaign.Id,
                CampaignTagId = tagId
            }));

            // One SaveChanges = one transaction for the campaign, its GM and its tags.
            await context.SaveChangesAsync();

            return await GetDetailsAsync(campaign.Id, userId);
        }

        public async Task<ServiceResult> UpdateAsync(string campaignId, CampaignInputDto dto, string userId)
        {
            Campaign? campaign = await context.Campaigns.FindAsync(campaignId);

            if (campaign == null)
            {
                return ServiceResult.NotFound(CampaignNotFound);
            }

            if (!await IsGmAsync(campaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict(CampaignCompleted);
            }

            int memberCount = await CountActiveMembersAsync(campaignId);
            if (dto.MaxPlayers < memberCount)
            {
                return ServiceResult.Invalid(
                    $"The campaign already has {memberCount} players (GM included); the maximum cannot be lower than that.");
            }

            List<string> requestedTagIds = dto.TagIds.Distinct().ToList();

            List<CampaignTagAssignment> currentAssignments = await context.campaignTagAssignments
                .Where(a => a.CampaignId == campaignId)
                .ToListAsync();

            HashSet<string> currentTagIds = currentAssignments.Select(a => a.CampaignTagId).ToHashSet();

            // Only newly added tags must be active; a tag deactivated later may stay on the campaign.
            List<string> addedTagIds = requestedTagIds.Where(id => !currentTagIds.Contains(id)).ToList();

            string? tagError = await ValidateNewTagsAsync(addedTagIds);
            if (tagError != null)
            {
                return ServiceResult.Invalid(tagError);
            }

            campaign.Name = dto.Name.Trim();
            campaign.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            campaign.IsPublic = dto.IsPublic;
            campaign.MaxPlayers = dto.MaxPlayers;

            context.campaignTagAssignments.RemoveRange(
                currentAssignments.Where(a => !requestedTagIds.Contains(a.CampaignTagId)));

            context.campaignTagAssignments.AddRange(addedTagIds.Select(tagId => new CampaignTagAssignment
            {
                CampaignId = campaignId,
                CampaignTagId = tagId
            }));

            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> ChangeStatusAsync(string campaignId, CampaignStatus newStatus, string userId)
        {
            Campaign? campaign = await context.Campaigns.FindAsync(campaignId);

            if (campaign == null)
            {
                return ServiceResult.NotFound(CampaignNotFound);
            }

            if (!await IsGmAsync(campaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            if (campaign.Status == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict(CampaignCompleted);
            }

            if (campaign.Status == newStatus)
            {
                return ServiceResult.Invalid($"The campaign is already {newStatus}.");
            }

            if (!Enum.IsDefined(newStatus))
            {
                return ServiceResult.Invalid("Unknown campaign status.");
            }

            campaign.Status = newStatus;

            if (newStatus == CampaignStatus.Completed)
            {
                campaign.CompletedAt = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(string campaignId, string userId)
        {
            Campaign? campaign = await context.Campaigns.FindAsync(campaignId);

            if (campaign == null)
            {
                return ServiceResult.NotFound(CampaignNotFound);
            }

            if (!await IsGmAsync(campaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            await using var transaction = await context.Database.BeginTransactionAsync();

            // CampaignTaskAssignment -> CampaignMember is NoAction, so the assignments are removed
            // first instead of relying on SQL Server's ordering of the two cascade paths.
            await context.CampaignTaskAssignments
                .Where(a => a.CampaignTask.CampaignId == campaignId)
                .ExecuteDeleteAsync();

            // Cascades: members, applications, invitations, tasks, journal entries, chat, tag assignments.
            context.Campaigns.Remove(campaign);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> LeaveAsync(string campaignId, string userId)
        {
            CampaignStatus? campaignStatus = await GetStatusAsync(campaignId);

            if (campaignStatus == null)
            {
                return ServiceResult.NotFound(CampaignNotFound);
            }

            if (campaignStatus == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict(CampaignCompleted);
            }

            CampaignMember? member = await GetActiveMemberAsync(campaignId, userId);

            if (member == null)
            {
                return ServiceResult.Invalid("You are not a member of this campaign.");
            }

            if (member.Role == CampaignMemberRole.GM)
            {
                return ServiceResult.Invalid("The GM cannot leave the campaign. Delete it instead.");
            }

            member.Status = CampaignMemberStatus.Left;
            member.LeftAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> KickMemberAsync(string campaignId, string memberId, string userId)
        {
            CampaignStatus? campaignStatus = await GetStatusAsync(campaignId);

            if (campaignStatus == null)
            {
                return ServiceResult.NotFound(CampaignNotFound);
            }

            if (!await IsGmAsync(campaignId, userId))
            {
                return ServiceResult.Forbidden(NotGm);
            }

            if (campaignStatus == CampaignStatus.Completed)
            {
                return ServiceResult.Conflict(CampaignCompleted);
            }

            CampaignMember? member = await context.CampaignMembers
                .FirstOrDefaultAsync(m => m.Id == memberId
                    && m.CampaignId == campaignId
                    && m.Status == CampaignMemberStatus.Active);

            if (member == null)
            {
                return ServiceResult.NotFound("Member not found.");
            }

            if (member.Role == CampaignMemberRole.GM)
            {
                return ServiceResult.Invalid("The GM cannot be kicked.");
            }

            member.Status = CampaignMemberStatus.Kicked;
            member.LeftAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        private IQueryable<CampaignSummaryDto> ToSummaries(IQueryable<Campaign> campaigns)
        {
            return campaigns.Select(c => new CampaignSummaryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Status = c.Status,
                IsPublic = c.IsPublic,
                MaxPlayers = c.MaxPlayers,
                // The GM plays too, so every active member counts toward MaxPlayers.
                PlayerCount = context.CampaignMembers.Count(m =>
                    m.CampaignId == c.Id
                    && m.Status == CampaignMemberStatus.Active),
                CreatorDisplayName = c.Creator != null ? c.Creator.DisplayName : null,
                CreatedAt = c.CreatedAt,
                Tags = context.campaignTagAssignments
                    .Where(a => a.CampaignId == c.Id)
                    .OrderBy(a => a.CampaignTag.Name)
                    .Select(a => new CampaignTagDto
                    {
                        Id = a.CampaignTag.Id,
                        Name = a.CampaignTag.Name,
                        Description = a.CampaignTag.Description,
                        IsActive = a.CampaignTag.IsActive
                    })
                    .ToList()
            });
        }

        private async Task<List<CampaignTagDto>> GetTagsAsync(string campaignId)
        {
            return await context.campaignTagAssignments
                .AsNoTracking()
                .Where(a => a.CampaignId == campaignId)
                .OrderBy(a => a.CampaignTag.Name)
                .Select(a => new CampaignTagDto
                {
                    Id = a.CampaignTag.Id,
                    Name = a.CampaignTag.Name,
                    Description = a.CampaignTag.Description,
                    IsActive = a.CampaignTag.IsActive
                })
                .ToListAsync();
        }

        // Returns an error message, or null when every tag exists and is active.
        private async Task<string?> ValidateNewTagsAsync(List<string> tagIds)
        {
            if (tagIds.Count == 0)
            {
                return null;
            }

            int validCount = await context.CampaignTags
                .CountAsync(t => tagIds.Contains(t.Id) && t.IsActive);

            return validCount == tagIds.Count ? null : "One or more tags do not exist.";
        }

        private async Task<CampaignStatus?> GetStatusAsync(string campaignId)
        {
            return await context.Campaigns
                .Where(c => c.Id == campaignId)
                .Select(c => (CampaignStatus?)c.Status)
                .FirstOrDefaultAsync();
        }

        private async Task<CampaignMember?> GetActiveMemberAsync(string campaignId, string userId)
        {
            return await context.CampaignMembers
                .FirstOrDefaultAsync(m => m.CampaignId == campaignId
                    && m.UserId == userId
                    && m.Status == CampaignMemberStatus.Active);
        }

        private async Task<bool> IsGmAsync(string campaignId, string userId)
        {
            return await context.CampaignMembers
                .AnyAsync(m => m.CampaignId == campaignId
                    && m.UserId == userId
                    && m.Role == CampaignMemberRole.GM
                    && m.Status == CampaignMemberStatus.Active);
        }

        // GM included: the GM plays too and takes one of the MaxPlayers places.
        private async Task<int> CountActiveMembersAsync(string campaignId)
        {
            return await context.CampaignMembers
                .CountAsync(m => m.CampaignId == campaignId
                    && m.Status == CampaignMemberStatus.Active);
        }
    }
}
