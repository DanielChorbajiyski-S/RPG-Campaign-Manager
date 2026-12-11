using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Account
{
    // Re-authentication required to request account deletion.
    public class AccountDeletionRequestDto
    {
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? TwoFactorCode { get; set; }
    }
}
