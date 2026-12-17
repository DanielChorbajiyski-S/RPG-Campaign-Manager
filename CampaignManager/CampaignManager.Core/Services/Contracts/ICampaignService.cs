using CampaignManager.Core.DTOs.Campaigns;
using CampaignManager.Core.DTOs.Common;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.Services.Contracts
{
    // userId is always the signed-in user. "GM" means an active member with Role = GM.
    public interface ICampaignService
    {
        // Public campaigns only, newest first. All filters are optional.
        // page is 1-based; pageSize is capped at 50.
        Task<PagedResult<CampaignSummaryDto>> GetPublicAsync(
            string? search, string? tagId, CampaignStatus? status, int page, int pageSize);

        // Campaigns the user is an active member of (as GM or player), with their role and character.
        // Active first, then recruiting, then completed.
        Task<List<MyCampaignSummaryDto>> GetMineAsync(string userId);

        // Public campaigns are visible to everyone; private ones only to active members.
        Task<ServiceResult<CampaignDetailsDto>> GetDetailsAsync(string campaignId, string userId);

        // The creator becomes the GM member, playing the given character (which must be theirs).
        Task<ServiceResult<CampaignDetailsDto>> CreateAsync(CampaignCreateDto dto, string userId);

        Task<ServiceResult> UpdateAsync(string campaignId, CampaignInputDto dto, string userId);

        // Recruiting <-> Active, and either -> Completed. Completed is final.
        Task<ServiceResult> ChangeStatusAsync(string campaignId, CampaignStatus newStatus, string userId);

        Task<ServiceResult> DeleteAsync(string campaignId, string userId);

        // A player leaves. The GM cannot leave their own campaign.
        Task<ServiceResult> LeaveAsync(string campaignId, string userId);

        // The GM kicks a player.
        Task<ServiceResult> KickMemberAsync(string campaignId, string memberId, string userId);
    }
}
