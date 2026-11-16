using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class ItemAttributeBonus
    {
        [Required]
        [ForeignKey(nameof(Item))]
        public string ItemId { get; set; } = string.Empty;
        public InventoryItem Item { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Stat))]
        public string StatId { get; set; } = string.Empty;
        public Stat Stat { get; set; } = null!;

        public int BonusValue { get; set; }
    }
}
