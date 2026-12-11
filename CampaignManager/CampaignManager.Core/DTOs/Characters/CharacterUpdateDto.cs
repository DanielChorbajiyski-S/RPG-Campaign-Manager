using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Characters
{
    // Archetype is fixed after creation, so it is not editable here.
    public class CharacterUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Url]
        [MaxLength(2048)]
        public string? PortraitUrl { get; set; }
    }
}
