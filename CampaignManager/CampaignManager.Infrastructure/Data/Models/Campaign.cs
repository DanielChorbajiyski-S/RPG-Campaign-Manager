using CampaignManager.Infrastructure.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{    public class Campaign
    {
        public Campaign()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Creator))]
        public string CreatorId { get; set; } = string.Empty;
        public User Creator { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public bool IsPublic { get; set; } = true;

        [Range(1, 10)]
        public int MaxPlayers { get; set; } = 4;

        [Required]
        public CampaignStatus Status { get; set; } = CampaignStatus.Recruiting;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }
    }
}
