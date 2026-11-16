using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampaignManager.Infrastructure.Data.Models
{
    public class Character
    {
        public Character()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2048)]
        public string? PortraitUrl { get; set; }

        [Required]
        [ForeignKey(nameof(Archetype))]
        public string ArchetypeId { get; set; } = string.Empty;
        public Archetype Archetype { get; set; } = null!;

        public int Level { get; set; } = 1;

        public int ExperiencePoints { get; set; } = 0;

        public int AvailableStatPoints { get; set; } = 10;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}