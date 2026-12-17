using CampaignManager.Core.DTOs.Characters;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Http;

namespace CampaignManager.Core.Services.Contracts
{
    // userId is always the signed-in user; only the owner may change a character.
    public interface ICharacterService
    {
        Task<List<CharacterSummaryDto>> GetMineAsync(string userId);

        Task<ServiceResult<CharacterDetailsDto>> GetDetailsAsync(string characterId);

        // Creates the character with one CharacterStat per Stat, starting from the archetype's base values.
        Task<ServiceResult<CharacterDetailsDto>> CreateAsync(CharacterCreateDto dto, string userId);

        Task<ServiceResult> UpdateAsync(string characterId, CharacterUpdateDto dto, string userId);

        // Validates and stores the uploaded photo, replaces the old one. Returns the new PortraitUrl.
        Task<ServiceResult<string>> SetPortraitAsync(string characterId, IFormFile file, string userId);

        Task<ServiceResult> RemovePortraitAsync(string characterId, string userId);

        Task<ServiceResult> AllocateStatPointsAsync(string characterId, AllocateStatPointsDto dto, string userId);

        Task<ServiceResult> SetItemEquippedAsync(string characterId, string itemId, bool isEquipped, string userId);

        // Refused while the character is an active member of a campaign that is not completed.
        // Otherwise: memberships keep their snapshots (CharacterId -> null), its applications are removed.
        Task<ServiceResult> DeleteAsync(string characterId, string userId);
    }
}
