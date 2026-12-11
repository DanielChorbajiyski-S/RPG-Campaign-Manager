using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Items
{
    // Admin create/update.
    public class InventoryItemInputDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public List<ItemStatBonusInputDto> Bonuses { get; set; } = new();
    }
}
