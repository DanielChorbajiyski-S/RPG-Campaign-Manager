using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CampaignMember
    {
        public CampaignMember()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Campaign))]
        public string CampaignId { get; set; } = string.Empty;
        public Campaign Campaign { get; set; } = null!;

        [ForeignKey(nameof(User))]
        public string? UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey(nameof(Character))]
        public string? CharacterId { get; set; }
        public Character? Character { get; set; }

        [Required]
        public string UsernameSnapshot { get; set; } = string.Empty;

        [Required]
        public string CharacterNameSnapshot { get; set; } = string.Empty;

        [Required]
        public string ArchetypeSnapshot { get; set; } = string.Empty;

        public int LevelSnapshot { get; set; }

        public string AttributesSnapshot { get; set; } = string.Empty;

        public CampaignMemberRole Role { get; set; } = CampaignMemberRole.Player;

        public CampaignMemberStatus Status { get; set; } = CampaignMemberStatus.Active;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LeftAt { get; set; }
    }
}
