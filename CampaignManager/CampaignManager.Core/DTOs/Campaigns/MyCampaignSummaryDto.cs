using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Campaigns
{
    // A campaign the signed-in user plays in, with their own place in it.
    public class MyCampaignSummaryDto : CampaignSummaryDto
    {
        public CampaignMemberRole MyRole { get; set; }

        public string MyCharacterName { get; set; } = string.Empty;
    }
}
