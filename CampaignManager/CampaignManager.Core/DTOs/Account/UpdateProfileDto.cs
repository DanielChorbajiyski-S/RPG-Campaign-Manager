using System.ComponentModel.DataAnnotations;
using static CampaignManager.Infrastructure.Data.Constraints.DbConstraints.UserConstants;

namespace CampaignManager.Core.DTOs.Account
{
    // The profile picture is set only by uploading a photo (IPhotoService), not by URL.
    public class UpdateProfileDto
    {
        [Required]
        [MaxLength(maxDisplayName)]
        public string DisplayName { get; set; } = string.Empty;

        [MaxLength(maxBioLength)]
        public string? Bio { get; set; }
    }
}
