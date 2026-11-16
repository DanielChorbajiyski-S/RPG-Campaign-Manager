using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CampaignManager.Infrastructure.Data.Enums;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignTask
    {
        public CampaignTask()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Campaign))]
        public string CampaignId { get; set; } = string.Empty;
        public Campaign Campaign { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public CampaignTaskStatus Status { get; set; } = CampaignTaskStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
