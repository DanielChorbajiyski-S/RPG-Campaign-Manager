using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignChatMessage
    {
        public CampaignChatMessage()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Campaign))]
        public string CampaignId { get; set; } = string.Empty;
        public Campaign Campaign { get; set; } = null!;

        [ForeignKey(nameof(Sender))]
        public string? SenderId { get; set; }
        public User? Sender { get; set; }

        [Required]
        [MaxLength(100)]
        public string SenderNameSnapshot { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
