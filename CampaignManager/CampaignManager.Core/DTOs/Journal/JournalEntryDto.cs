namespace CampaignManager.Core.DTOs.Journal
{
    public class JournalEntryDto
    {
        public string Id { get; set; } = string.Empty;

        public string CampaignId { get; set; } = string.Empty;

        public string? AuthorId { get; set; }

        public string AuthorNameSnapshot { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
