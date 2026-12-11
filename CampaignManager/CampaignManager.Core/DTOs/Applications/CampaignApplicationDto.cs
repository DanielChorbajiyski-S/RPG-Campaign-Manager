namespace CampaignManager.Core.DTOs.Applications
{
    public class CampaignApplicationDto
    {
        public string Id { get; set; } = string.Empty;

        public string CampaignId { get; set; } = string.Empty;

        public string CampaignName { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string UserDisplayName { get; set; } = string.Empty;

        public string CharacterId { get; set; } = string.Empty;

        public string CharacterName { get; set; } = string.Empty;

        public string ArchetypeName { get; set; } = string.Empty;

        public int CharacterLevel { get; set; }

        public string? Message { get; set; }

        public DateTime AppliedAt { get; set; }
    }
}
