using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Invitations
{
    // The invited player picks which character joins the campaign.
    public class AcceptInvitationDto
    {
        [Required]
        public string CharacterId { get; set; } = string.Empty;
    }
}
