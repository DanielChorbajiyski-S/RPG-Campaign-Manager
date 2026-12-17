using CampaignManager.Core.DTOs.Invitations;
using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    // Invitations are temporary: accepting, declining or cancelling removes them.
    // Expired invitations are never returned and cannot be accepted.
    // userId is always the signed-in user.
    public interface ICampaignInvitationService
    {
        // GM only. One open invitation per user and campaign. Works for private campaigns too.
        Task<ServiceResult<CampaignInvitationDto>> InviteAsync(string campaignId, CampaignInvitationInputDto dto, string userId);

        // Invitations the user has received.
        Task<List<CampaignInvitationDto>> GetMineAsync(string userId);

        // GM only.
        Task<ServiceResult<List<CampaignInvitationDto>>> GetForCampaignAsync(string campaignId, string userId);

        // The invited user, choosing the character to play. Removes their application to the campaign.
        Task<ServiceResult> AcceptAsync(string invitationId, AcceptInvitationDto dto, string userId);

        // The invited user.
        Task<ServiceResult> DeclineAsync(string invitationId, string userId);

        // GM only: withdraws an invitation.
        Task<ServiceResult> CancelAsync(string invitationId, string userId);
    }
}
