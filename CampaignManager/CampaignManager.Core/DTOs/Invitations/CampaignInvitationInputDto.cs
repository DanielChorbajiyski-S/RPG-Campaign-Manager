using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Invitations
{
    // CampaignId comes from the route; InvitedByUserId from the signed-in user.
    public class CampaignInvitationInputDto
    {
        [Required]
        public string InvitedUserId { get; set; } = string.Empty;

        public DateTime? ExpiresAt { get; set; }
    }
}
