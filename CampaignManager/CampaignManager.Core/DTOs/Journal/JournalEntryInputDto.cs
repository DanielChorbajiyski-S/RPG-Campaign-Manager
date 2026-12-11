using System.ComponentModel.DataAnnotations;

namespace CampaignManager.Core.DTOs.Journal
{
    // CampaignId comes from the route; author from the signed-in user.
    public class JournalEntryInputDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
