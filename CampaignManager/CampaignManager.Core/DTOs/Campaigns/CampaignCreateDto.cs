using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Campaigns
{
    // The GM plays too, so a campaign is created together with the GM's character.
    // Updates use CampaignInputDto: the GM's character is not changed there.
    public class CampaignCreateDto : CampaignInputDto
    {
        [Required]
        public string CharacterId { get; set; } = string.Empty;
    }
}
