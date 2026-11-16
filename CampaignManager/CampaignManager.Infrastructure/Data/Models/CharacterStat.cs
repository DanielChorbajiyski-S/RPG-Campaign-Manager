using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CharacterStat
    {
        [Required]
        [ForeignKey(nameof(Character))]
        public string CharacterId { get; set; } = string.Empty;
        public Character Character { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Stat))]
        public string StatId { get; set; } = string.Empty;
        public Stat Stat { get; set; } = null!;

        public int Value { get; set; }

    }
}
