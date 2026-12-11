namespace CampaignManager.Core.DTOs.Characters
{
    public class CharacterDetailsDto
    {
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? PortraitUrl { get; set; }

        public string ArchetypeId { get; set; } = string.Empty;

        public string ArchetypeName { get; set; } = string.Empty;

        public int Level { get; set; }

        public int ExperiencePoints { get; set; }

        public int AvailableStatPoints { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<CharacterStatDto> Stats { get; set; } = new();

        public List<CharacterItemDto> Items { get; set; } = new();
    }
}
