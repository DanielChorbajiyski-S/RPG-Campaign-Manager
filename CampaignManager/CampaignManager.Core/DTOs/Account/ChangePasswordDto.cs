using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Account
{
    // The strength rules for NewPassword are Identity's password options, checked by UserManager.
    public class ChangePasswordDto
    {
        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "The new passwords do not match.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
