using CampaignManager.Core.DTOs.Archetypes;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class ArchetypeService : IArchetypeService
    {
        private readonly ApplicationDbContext context;

        public ArchetypeService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<ArchetypeDto>> GetAllAsync(bool activeOnly = true)
        {
            IQueryable<Archetype> archetypes = context.Archetypes.AsNoTracking();

            if (activeOnly)
            {
                archetypes = archetypes.Where(a => a.IsActive);
            }

            return await archetypes
                .OrderBy(a => a.Name)
                .Select(a => new ArchetypeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    IsActive = a.IsActive,
                    BaseStats = context.ArchetypeBaseStats
                        .Where(b => b.ArchetypeId == a.Id)
                        .OrderBy(b => b.Attribute.Name)
                        .Select(b => new ArchetypeBaseStatDto
                        {
                            StatId = b.AttributeId,
                            StatName = b.Attribute.Name,
                            BaseValue = b.BaseValue
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<ArchetypeDto?> GetByIdAsync(string id)
        {
            return await context.Archetypes
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new ArchetypeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    IsActive = a.IsActive,
                    BaseStats = context.ArchetypeBaseStats
                        .Where(b => b.ArchetypeId == a.Id)
                        .OrderBy(b => b.Attribute.Name)
                        .Select(b => new ArchetypeBaseStatDto
                        {
                            StatId = b.AttributeId,
                            StatName = b.Attribute.Name,
                            BaseValue = b.BaseValue
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}
