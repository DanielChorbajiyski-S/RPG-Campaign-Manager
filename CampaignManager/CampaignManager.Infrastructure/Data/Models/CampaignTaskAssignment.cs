using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignTaskAssignment
    {
        [Required]
        [ForeignKey(nameof(CampaignTask))]
        public string CampaignTaskId { get; set; } = string.Empty;
        public CampaignTask CampaignTask { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(CampaignMember))]
        public string CampaignMemberId { get; set; } = string.Empty;
        public CampaignMember CampaignMember { get; set; } = null!;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletedAt { get; set; }
    }
}
