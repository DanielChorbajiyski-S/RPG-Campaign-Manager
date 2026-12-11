using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Tasks
{
    public class CampaignTaskCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime? DueAt { get; set; }

        // CampaignMember ids (not user ids).
        public List<string> AssignedMemberIds { get; set; } = new();
    }
}
