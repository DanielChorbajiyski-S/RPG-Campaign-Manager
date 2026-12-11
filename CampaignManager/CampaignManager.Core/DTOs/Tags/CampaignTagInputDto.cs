using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Tags
{
    // Admin create/update.
    public class CampaignTagInputDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
