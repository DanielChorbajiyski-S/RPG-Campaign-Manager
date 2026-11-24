using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static CampaignManager.Infrastructure.Data.Constraints.DbConstraints.UserConstants;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class User : IdentityUser
    {
        [Required]
        [MaxLength(maxDisplayName)]
        public string DisplayName { get; set; } = string.Empty;

        [MaxLength(maxUrlLength)]
        public string? ProfilePictureUrl { get; set; }

        [MaxLength(maxBioLength)]
        public string? Bio { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // null = normal account. Set (UTC) = deletion requested; the account is erased
        // 30 days after this date unless the user cancels (which sets it back to null).
        public DateTime? DeletionRequestedAt { get; set; }
    }
}
