using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Campaigns;
using CampaignManager.Core.DTOs.Common;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Browsing public campaigns is open to anyone; everything else is for players.
    // GM-only actions (update, status, delete, kick) are enforced by the service,
    // because "GM" is a role inside one campaign, not an account role.
    [Route("api/campaigns")]
    [Authorize(Policy = Policies.Player)]
    public class CampaignsController : ApiControllerBase
    {
        private readonly ICampaignService campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            this.campaignService = campaignService;
        }

        // GET api/campaigns?search=crown&tagId=...&status=Recruiting&page=2&pageSize=20
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResult<CampaignSummaryDto>>> GetPublic(
            string? search, string? tagId, CampaignStatus? status, int page = 1, int pageSize = 20)
        {
            return await campaignService.GetPublicAsync(search, tagId, status, page, pageSize);
        }

        // Campaigns the signed-in user plays in, as GM or player.
        [HttpGet("mine")]
        public async Task<ActionResult<List<MyCampaignSummaryDto>>> GetMine()
        {
            return await campaignService.GetMineAsync(UserId);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            return FromResult(await campaignService.GetDetailsAsync(id, UserId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CampaignCreateDto dto)
        {
            ServiceResult<CampaignDetailsDto> result = await campaignService.CreateAsync(dto, UserId);

            return result.Succeeded
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : Error(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, CampaignInputDto dto)
        {
            return FromResult(await campaignService.UpdateAsync(id, dto, UserId));
        }

        // Body: { "status": "Active" }
        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeStatus(string id, CampaignStatusUpdateDto dto)
        {
            return FromResult(await campaignService.ChangeStatusAsync(id, dto.Status!.Value, UserId));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            return FromResult(await campaignService.DeleteAsync(id, UserId));
        }

        [HttpPost("{id}/leave")]
        public async Task<IActionResult> Leave(string id)
        {
            return FromResult(await campaignService.LeaveAsync(id, UserId));
        }

        [HttpPost("{id}/members/{memberId}/kick")]
        public async Task<IActionResult> Kick(string id, string memberId)
        {
            return FromResult(await campaignService.KickMemberAsync(id, memberId, UserId));
        }
    }
}
