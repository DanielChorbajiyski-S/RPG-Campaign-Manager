using CampaignManager.Infrastructure.Data.Enums;

namespace CampaignManager.Core.DTOs.Members
{
    // Built from the snapshot fields, so it still works after the user/character is deleted.
    public class CampaignMemberDto
    {
        public string Id { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public string? CharacterId { get; set; }

        public string UsernameSnapshot { get; set; } = string.Empty;

        public string CharacterNameSnapshot { get; set; } = string.Empty;

        public string ArchetypeSnapshot { get; set; } = string.Empty;

        public int LevelSnapshot { get; set; }

        // Raw JSON as stored, e.g. {"Strength":12,...}
        public string AttributesSnapshot { get; set; } = string.Empty;

        public CampaignMemberRole Role { get; set; }

        public CampaignMemberStatus Status { get; set; }

        public DateTime JoinedAt { get; set; }

        public DateTime? LeftAt { get; set; }
    }
}
