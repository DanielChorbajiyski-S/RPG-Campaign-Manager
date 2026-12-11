using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Applications
{
    // CampaignId comes from the route; UserId from the signed-in user.
    public class CampaignApplicationInputDto
    {
        [Required]
        public string CharacterId { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Message { get; set; }
    }
}
