namespace CampaignManager.Core.DTOs.Invitations
{
    public class CampaignInvitationDto
    {
        public string Id { get; set; } = string.Empty;

        public string CampaignId { get; set; } = string.Empty;

        public string CampaignName { get; set; } = string.Empty;

        public string InvitedUserId { get; set; } = string.Empty;

        public string InvitedUserDisplayName { get; set; } = string.Empty;

        public string InvitedByUserId { get; set; } = string.Empty;

        public string InvitedByDisplayName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }
    }
}
