namespace CampaignManager.Core.DTOs.Tasks
{
    public class CampaignTaskAssignmentDto
    {
        public string CampaignMemberId { get; set; } = string.Empty;

        public string UsernameSnapshot { get; set; } = string.Empty;

        public string CharacterNameSnapshot { get; set; } = string.Empty;

        // False once the member has left or been kicked. Their assignment stays as a record
        // but no longer counts toward finishing the task.
        public bool MemberIsActive { get; set; }

        public DateTime AssignedAt { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
