namespace CampaignManager.Core.DTOs.Items
{
    public class ItemStatBonusDto
    {
        public string StatId { get; set; } = string.Empty;

        public string StatName { get; set; } = string.Empty;

        public int BonusValue { get; set; }
    }
}
