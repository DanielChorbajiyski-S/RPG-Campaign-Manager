using CampaignManager.Core.DTOs.Tags;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CampaignTagService : ICampaignTagService
    {
        private readonly ApplicationDbContext context;

        public CampaignTagService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<CampaignTagDto>> GetAllAsync(bool activeOnly = true)
        {
            IQueryable<CampaignTag> tags = context.CampaignTags.AsNoTracking();

            if (activeOnly)
            {
                tags = tags.Where(t => t.IsActive);
            }

            return await tags
                .OrderBy(t => t.Name)
                .Select(t => new CampaignTagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .ToListAsync();
        }
    }
}
