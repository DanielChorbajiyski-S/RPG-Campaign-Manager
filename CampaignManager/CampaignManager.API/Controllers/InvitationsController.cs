using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Invitations;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Players only. GM-only actions (invite, list, cancel) and invitee-only actions
    // (accept, decline) are checked by the service.
    [Authorize(Policy = Policies.Player)]
    public class InvitationsController : ApiControllerBase
    {
        private readonly ICampaignInvitationService invitationService;

        public InvitationsController(ICampaignInvitationService invitationService)
        {
            this.invitationService = invitationService;
        }

        // GM of the campaign.
        [HttpPost("api/campaigns/{campaignId}/invitations")]
        public async Task<IActionResult> Invite(string campaignId, CampaignInvitationInputDto dto)
        {
            ServiceResult<CampaignInvitationDto> result = await invitationService.InviteAsync(campaignId, dto, UserId);

            return result.Succeeded
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : Error(result);
        }

        // GM of the campaign.
        [HttpGet("api/campaigns/{campaignId}/invitations")]
        public async Task<IActionResult> GetForCampaign(string campaignId)
        {
            return FromResult(await invitationService.GetForCampaignAsync(campaignId, UserId));
        }

        // Invitations the signed-in user has received.
        [HttpGet("api/invitations/mine")]
        public async Task<ActionResult<List<CampaignInvitationDto>>> GetMine()
        {
            return await invitationService.GetMineAsync(UserId);
        }

        // The invited user.
        [HttpPost("api/invitations/{id}/accept")]
        public async Task<IActionResult> Accept(string id, AcceptInvitationDto dto)
        {
            return FromResult(await invitationService.AcceptAsync(id, dto, UserId));
        }

        // The invited user.
        [HttpPost("api/invitations/{id}/decline")]
        public async Task<IActionResult> Decline(string id)
        {
            return FromResult(await invitationService.DeclineAsync(id, UserId));
        }

        // GM of the campaign.
        [HttpDelete("api/invitations/{id}")]
        public async Task<IActionResult> Cancel(string id)
        {
            return FromResult(await invitationService.CancelAsync(id, UserId));
        }
    }
}
