using CampaignManager.Core.DTOs.Tasks;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.Services.Contracts
{
    // The campaign's task board. Active members read it; the GM manages it;
    // each assigned member marks their own part done.
    public interface ICampaignTaskService
    {
        // Active members. Open tasks first, then by due date.
        Task<ServiceResult<List<CampaignTaskDto>>> GetForCampaignAsync(
            string campaignId, CampaignTaskStatus? status, string userId);

        // Active members of the task's campaign.
        Task<ServiceResult<CampaignTaskDto>> GetAsync(string taskId, string userId);

        // Tasks assigned to the user in campaigns they are still part of.
        Task<List<MyCampaignTaskDto>> GetMineAsync(string userId, bool includeFinished);

        // GM. Notifies every assignee.
        Task<ServiceResult<CampaignTaskDto>> CreateAsync(string campaignId, CampaignTaskCreateDto dto, string userId);

        // GM. The assignment list replaces the current one; newly assigned members are notified,
        // members who stay keep their progress.
        Task<ServiceResult<CampaignTaskDto>> UpdateAsync(string taskId, CampaignTaskUpdateDto dto, string userId);

        // GM.
        Task<ServiceResult> DeleteAsync(string taskId, string userId);

        // The assigned member, for their own assignment. The task's status follows:
        // some parts done -> InProgress, every active assignee done -> Completed.
        Task<ServiceResult<CampaignTaskDto>> SetMyAssignmentCompletedAsync(string taskId, bool completed, string userId);
    }
}
