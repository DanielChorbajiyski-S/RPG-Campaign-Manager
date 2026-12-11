using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Archetypes
{
    // Admin create/update.
    public class ArchetypeInputDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public List<ArchetypeBaseStatInputDto> BaseStats { get; set; } = new();
    }
}
