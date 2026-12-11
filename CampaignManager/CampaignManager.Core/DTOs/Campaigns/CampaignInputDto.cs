using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Campaigns
{
    // Create/update. Status is changed by dedicated service actions, not here.
    public class CampaignInputDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public bool IsPublic { get; set; } = true;

        [Range(1, 10)]
        public int MaxPlayers { get; set; } = 4;

        public List<string> TagIds { get; set; } = new();
    }
}
