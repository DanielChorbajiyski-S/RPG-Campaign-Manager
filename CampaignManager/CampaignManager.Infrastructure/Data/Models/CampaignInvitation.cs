using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignInvitation
    {
        public CampaignInvitation()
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
        [ForeignKey(nameof(InvitedUser))]
        public string InvitedUserId { get; set; } = string.Empty;
        public User InvitedUser { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(InvitedByUser))]
        public string InvitedByUserId { get; set; } = string.Empty;
        public User InvitedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiresAt { get; set; }
    }
}
