using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Tasks;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Players only. Inside the campaign the service decides: active members read the board,
    // the GM manages it, assigned members tick off their own part.
    [Authorize(Policy = Policies.Player)]
    public class TasksController : ApiControllerBase
    {
        private readonly ICampaignTaskService taskService;

        public TasksController(ICampaignTaskService taskService)
        {
            this.taskService = taskService;
        }

        // Active members. Optional ?status=Pending|InProgress|Completed|Cancelled.
        [HttpGet("api/campaigns/{campaignId}/tasks")]
        public async Task<IActionResult> GetForCampaign(string campaignId, [FromQuery] CampaignTaskStatus? status)
        {
            return FromResult(await taskService.GetForCampaignAsync(campaignId, status, UserId));
        }

        // GM of the campaign.
        [HttpPost("api/campaigns/{campaignId}/tasks")]
        public async Task<IActionResult> Create(string campaignId, CampaignTaskCreateDto dto)
        {
            ServiceResult<CampaignTaskDto> result = await taskService.CreateAsync(campaignId, dto, UserId);

            return result.Succeeded
                ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
                : Error(result);
        }

        // Tasks assigned to the signed-in user, across their campaigns. ?includeFinished=true for all.
        [HttpGet("api/tasks/mine")]
        public async Task<ActionResult<List<MyCampaignTaskDto>>> GetMine([FromQuery] bool includeFinished = false)
        {
            return await taskService.GetMineAsync(UserId, includeFinished);
        }

        // Active members of the task's campaign.
        [HttpGet("api/tasks/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            return FromResult(await taskService.GetAsync(id, UserId));
        }

        // GM of the campaign.
        [HttpPut("api/tasks/{id}")]
        public async Task<IActionResult> Update(string id, CampaignTaskUpdateDto dto)
        {
            return FromResult(await taskService.UpdateAsync(id, dto, UserId));
        }

        // GM of the campaign.
        [HttpDelete("api/tasks/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            return FromResult(await taskService.DeleteAsync(id, UserId));
        }

        // The assigned member: their own part is done. Returns the task with its new status.
        [HttpPost("api/tasks/{id}/complete")]
        public async Task<IActionResult> Complete(string id)
        {
            return FromResult(await taskService.SetMyAssignmentCompletedAsync(id, true, UserId));
        }

        // The assigned member: their own part is open again.
        [HttpPost("api/tasks/{id}/reopen")]
        public async Task<IActionResult> Reopen(string id)
        {
            return FromResult(await taskService.SetMyAssignmentCompletedAsync(id, false, UserId));
        }
    }
}
