using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Characters
{
    // Archetype is fixed after creation, so it is not editable here.
    // The portrait is set only by uploading a photo (ICharacterService.SetPortraitAsync).
    public class CharacterUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
