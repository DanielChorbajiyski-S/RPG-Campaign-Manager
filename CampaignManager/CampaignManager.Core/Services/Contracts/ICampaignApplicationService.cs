using CampaignManager.Core.DTOs.Applications;
using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    // Applications are temporary: accepting, rejecting or withdrawing removes them.
    // userId is always the signed-in user.
    public interface ICampaignApplicationService
    {
        // Public, recruiting campaigns only; one open application per user and campaign.
        Task<ServiceResult<CampaignApplicationDto>> ApplyAsync(string campaignId, CampaignApplicationInputDto dto, string userId);

        // The user's own open applications.
        Task<List<CampaignApplicationDto>> GetMineAsync(string userId);

        // GM only.
        Task<ServiceResult<List<CampaignApplicationDto>>> GetForCampaignAsync(string campaignId, string userId);

        // GM only. Adds the applicant as a player and removes their invitations to the campaign.
        Task<ServiceResult> AcceptAsync(string applicationId, string userId);

        // GM only.
        Task<ServiceResult> RejectAsync(string applicationId, string userId);

        // The applicant only.
        Task<ServiceResult> WithdrawAsync(string applicationId, string userId);
    }
}
