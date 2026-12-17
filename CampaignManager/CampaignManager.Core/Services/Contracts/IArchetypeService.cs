using CampaignManager.Core.DTOs.Archetypes;

namespace CampaignManager.Core.Services.Contracts
{
    // Read-only lookups for the character creation screen.
    public interface IArchetypeService
    {
        Task<List<ArchetypeDto>> GetAllAsync(bool activeOnly = true);

        Task<ArchetypeDto?> GetByIdAsync(string id);
    }
}
