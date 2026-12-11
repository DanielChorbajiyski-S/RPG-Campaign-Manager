using System.ComponentModel.DataAnnotations;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Tasks
{
    public class CampaignTaskUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime? DueAt { get; set; }

        [EnumDataType(typeof(CampaignTaskStatus))]
        public CampaignTaskStatus Status { get; set; }

        public List<string> AssignedMemberIds { get; set; } = new();
    }
}
