using CampaignManager.Core.DTOs.Tags;

namespace CampaignManager.Core.Services.Contracts
{
    // Read-only lookups for the campaign create/edit and browse screens.
    public interface ICampaignTagService
    {
        Task<List<CampaignTagDto>> GetAllAsync(bool activeOnly = true);
    }
}
