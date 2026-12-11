namespace CampaignManager.Core.DTOs.Tasks
{
    public class CampaignTaskAssignmentDto
    {
        public string CampaignMemberId { get; set; } = string.Empty;

        public string UsernameSnapshot { get; set; } = string.Empty;

        public string CharacterNameSnapshot { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
