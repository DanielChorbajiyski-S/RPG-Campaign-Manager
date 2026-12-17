using CampaignManager.Core.DTOs.Tags;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Campaigns
{
    // For campaign lists/browsing.
    public class CampaignSummaryDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public CampaignStatus Status { get; set; }

        public bool IsPublic { get; set; }

        public int MaxPlayers { get; set; }

        // Active members, GM included: the GM plays too and takes a MaxPlayers place.
        public int PlayerCount { get; set; }

        public string? CreatorDisplayName { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<CampaignTagDto> Tags { get; set; } = new();
    }
}
