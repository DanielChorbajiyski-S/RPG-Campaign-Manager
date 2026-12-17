namespace CampaignManager.Core.DTOs.Account
{
    // Who is signed in: what the client needs for the navigation bar and to decide what to show.
    public class CurrentUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }

        public List<string> Roles { get; set; } = new();

        // Set while the 30-day deletion grace period runs; gameplay endpoints refuse the user then.
        public DateTime? DeletionRequestedAt { get; set; }
    }
}
