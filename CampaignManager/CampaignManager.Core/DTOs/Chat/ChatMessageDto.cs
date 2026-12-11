namespace CampaignManager.Core.DTOs.Chat
{
    public class ChatMessageDto
    {
        public string Id { get; set; } = string.Empty;

        public string CampaignId { get; set; } = string.Empty;

        public string? SenderId { get; set; }

        public string SenderNameSnapshot { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }
    }
}
