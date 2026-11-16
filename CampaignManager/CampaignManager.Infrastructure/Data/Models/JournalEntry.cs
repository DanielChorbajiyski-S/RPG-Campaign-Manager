using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class JournalEntry
    {
        public JournalEntry()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [ForeignKey(nameof(Author))]
        public string? AuthorId { get; set; }
        public User? Author { get; set; }

        [Required]
        [MaxLength(100)]
        public string AuthorNameSnapshot { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Campaign))]
        public string CampaignId { get; set; } = string.Empty;

        public Campaign Campaign { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? EditedAt { get; set; }
    }
}
