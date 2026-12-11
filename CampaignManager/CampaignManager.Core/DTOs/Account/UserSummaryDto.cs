namespace CampaignManager.Core.DTOs.Account
{
    // What other users may see about a user.
    public class UserSummaryDto
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public string? Bio { get; set; }
    }
}
