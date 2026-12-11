namespace CampaignManager.Core.DTOs.Archetypes
{
    public class ArchetypeDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public List<ArchetypeBaseStatDto> BaseStats { get; set; } = new();
    }
}
