using CampaignManager.Core.DTOs.Items;

namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterItemDto
    {
        public string ItemId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsEquipped { get; set; }

        public DateTime AcquiredAt { get; set; }

        public List<ItemStatBonusDto> Bonuses { get; set; } = new();
    }
}
