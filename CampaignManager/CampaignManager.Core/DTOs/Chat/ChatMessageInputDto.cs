using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Chat
{
    public class ChatMessageInputDto
    {
        [Required]
        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;
    }
}
