using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Url]
        [MaxLength(2048)]
        public string? PortraitUrl { get; set; }

        [Required]
        public string ArchetypeId { get; set; } = string.Empty;
    }
}
