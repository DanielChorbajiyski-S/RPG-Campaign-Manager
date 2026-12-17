namespace CampaignManager.Core.DTOs.Tasks
{
    // A task assigned to the signed-in user, listed across all their campaigns.
    public class MyCampaignTaskDto : CampaignTaskDto
    {
        public string CampaignName { get; set; } = string.Empty;

        // The user's own part of the task.
        public bool MyAssignmentCompleted { get; set; }
    }
}
