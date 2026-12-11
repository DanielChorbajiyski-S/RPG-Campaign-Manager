namespace CampaignManager.Core.DTOs.Archetypes
{
    public class ArchetypeBaseStatDto
    {
        public string StatId { get; set; } = string.Empty;

        public string StatName { get; set; } = string.Empty;

        public int BaseValue { get; set; }
    }
}
