namespace CampaignManager.Core.DTOs.Account
{
    // The signed-in user's own profile.
    public class UserProfileDto
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public string? Bio { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DeletionRequestedAt { get; set; }
    }
}
