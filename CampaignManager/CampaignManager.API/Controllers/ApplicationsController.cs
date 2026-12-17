using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Applications;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Players only. Who may do what inside a campaign (GM accepts/rejects, applicant withdraws)
    // is checked by the service.
    [Authorize(Policy = Policies.Player)]
    public class ApplicationsController : ApiControllerBase
    {
        private readonly ICampaignApplicationService applicationService;

        public ApplicationsController(ICampaignApplicationService applicationService)
        {
            this.applicationService = applicationService;
        }

        [HttpPost("api/campaigns/{campaignId}/applications")]
        public async Task<IActionResult> Apply(string campaignId, CampaignApplicationInputDto dto)
        {
            ServiceResult<CampaignApplicationDto> result = await applicationService.ApplyAsync(campaignId, dto, UserId);

            return result.Succeeded
                ? StatusCode(StatusCodes.Status201Created, result.Value)
                : Error(result);
        }

        // GM of the campaign.
        [HttpGet("api/campaigns/{campaignId}/applications")]
        public async Task<IActionResult> GetForCampaign(string campaignId)
        {
            return FromResult(await applicationService.GetForCampaignAsync(campaignId, UserId));
        }

        [HttpGet("api/applications/mine")]
        public async Task<ActionResult<List<CampaignApplicationDto>>> GetMine()
        {
            return await applicationService.GetMineAsync(UserId);
        }

        // GM of the campaign.
        [HttpPost("api/applications/{id}/accept")]
        public async Task<IActionResult> Accept(string id)
        {
            return FromResult(await applicationService.AcceptAsync(id, UserId));
        }

        // GM of the campaign.
        [HttpPost("api/applications/{id}/reject")]
        public async Task<IActionResult> Reject(string id)
        {
            return FromResult(await applicationService.RejectAsync(id, UserId));
        }

        // The applicant.
        [HttpDelete("api/applications/{id}")]
        public async Task<IActionResult> Withdraw(string id)
        {
            return FromResult(await applicationService.WithdrawAsync(id, UserId));
        }
    }
}
