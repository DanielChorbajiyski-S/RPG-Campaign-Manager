using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Archetypes
{
    public class ArchetypeBaseStatInputDto
    {
        [Required]
        public string StatId { get; set; } = string.Empty;

        public int BaseValue { get; set; }
    }
}
