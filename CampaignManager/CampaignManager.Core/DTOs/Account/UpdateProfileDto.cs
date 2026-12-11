using System.ComponentModel.DataAnnotations;
using static CampaignManager.Infrastructure.Data.Constraints.DbConstraints.UserConstants;

namespace CampaignManager.Core.DTOs.Account
{
    public class UpdateProfileDto
    {
        [Required]
        [MaxLength(maxDisplayName)]
        public string DisplayName { get; set; } = string.Empty;

        [Url]
        [MaxLength(maxUrlLength)]
        public string? ProfilePictureUrl { get; set; }

        [MaxLength(maxBioLength)]
        public string? Bio { get; set; }
    }
}
