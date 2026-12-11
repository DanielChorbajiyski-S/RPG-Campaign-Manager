namespace CampaignManager.Core.DTOs.Items
{
    public class InventoryItemDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<ItemStatBonusDto> Bonuses { get; set; } = new();
    }
}
