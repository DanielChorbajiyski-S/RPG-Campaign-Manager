using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignApplication
    {
        public CampaignApplication()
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
        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Character))]
        public string CharacterId { get; set; } = string.Empty;
        public Character Character { get; set; } = null!;

        [MaxLength(500)]
        public string? Message { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
