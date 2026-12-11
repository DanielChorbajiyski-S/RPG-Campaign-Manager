using CampaignManager.Core.DTOs.Members;
using CampaignManager.Core.DTOs.Tags;
using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Campaigns
{
    public class CampaignDetailsDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsPublic { get; set; }

        public int MaxPlayers { get; set; }

        public CampaignStatus Status { get; set; }

        public string? CreatorId { get; set; }

        public string? CreatorDisplayName { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public List<CampaignTagDto> Tags { get; set; } = new();

        public List<CampaignMemberDto> Members { get; set; } = new();
    }
}
