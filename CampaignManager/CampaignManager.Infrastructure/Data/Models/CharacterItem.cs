using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class CharacterItem
    {
        [Required]
        [ForeignKey(nameof(Character))]
        public string CharacterId { get; set; } = string.Empty;
        public Character Character { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Item))]
        public string ItemId { get; set; } = string.Empty;
        public InventoryItem Item { get; set; } = null!;

        public bool IsEquipped { get; set; } = false;

        public DateTime AcquiredAt { get; set; } = DateTime.UtcNow;
    }
}
