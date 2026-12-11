using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Tasks
{
    public class CampaignTaskDto
    {
        public string Id { get; set; } = string.Empty;

        public string CampaignId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public CampaignTaskStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DueAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public List<CampaignTaskAssignmentDto> Assignments { get; set; } = new();
    }
}
