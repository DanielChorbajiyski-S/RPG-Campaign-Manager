using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Characters
{
    // Spends Character.AvailableStatPoints; the service checks the total does not exceed them.
    public class AllocateStatPointsDto
    {
        [Required]
        [MinLength(1)]
        public List<StatPointAllocationDto> Allocations { get; set; } = new();
    }

    public class StatPointAllocationDto
    {
        [Required]
        public string StatId { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Points { get; set; }
    }
}
