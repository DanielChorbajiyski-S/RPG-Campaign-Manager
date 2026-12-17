using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string ArchetypeId { get; set; } = string.Empty;
    }
}
