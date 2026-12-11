namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterSummaryDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? PortraitUrl { get; set; }

        public string ArchetypeName { get; set; } = string.Empty;

        public int Level { get; set; }
    }
}
