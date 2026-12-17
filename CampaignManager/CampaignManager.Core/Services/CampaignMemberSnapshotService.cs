using System.Text.Json;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignMemberSnapshotService : ICampaignMemberSnapshotService
    {
        private readonly ApplicationDbContext context;

        public CampaignMemberSnapshotService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> ApplySnapshotAsync(CampaignMember member, string characterId)
        {
            var character = await context.Characters
                .AsNoTracking()
                .Where(c => c.Id == characterId)
                .Select(c => new
                {
                    c.Id,
                    c.UserId,
                    UserName = c.User.UserName,
                    c.Name,
                    ArchetypeName = c.Archetype.Name,
                    c.Level
                })
                .FirstOrDefaultAsync();

            if (character == null)
            {
                return false;
            }

            // Raw stat values without equipment bonuses, e.g. {"Strength":14,"Dexterity":12,...},
            // the same format as the seed data.
            var stats = await context.CharacterStats
                .AsNoTracking()
                .Where(cs => cs.CharacterId == characterId)
                .OrderBy(cs => cs.Stat.Name)
                .Select(cs => new { cs.Stat.Name, cs.Value })
                .ToListAsync();

            Dictionary<string, int> attributes = stats.ToDictionary(s => s.Name, s => s.Value);

            member.CharacterId = character.Id;
            member.UserId = character.UserId;
            member.UsernameSnapshot = character.UserName ?? string.Empty;
            member.CharacterNameSnapshot = character.Name;
            member.ArchetypeSnapshot = character.ArchetypeName;
            member.LevelSnapshot = character.Level;
            member.AttributesSnapshot = JsonSerializer.Serialize(attributes);

            return true;
        }
    }
}
