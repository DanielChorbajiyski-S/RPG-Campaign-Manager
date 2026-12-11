using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Items
{
    public class ItemStatBonusInputDto
    {
        [Required]
        public string StatId { get; set; } = string.Empty;

        public int BonusValue { get; set; }
    }
}
