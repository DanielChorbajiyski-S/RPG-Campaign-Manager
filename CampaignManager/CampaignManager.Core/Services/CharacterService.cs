using CampaignManager.Core.DTOs.Characters;
using CampaignManager.Core.DTOs.Items;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Photos;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Enums;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class CharacterService : ICharacterService
    {
        private const string CharacterNotFound = "Character not found.";
        private const string NotOwner = "You can only change your own characters.";

        private readonly ApplicationDbContext context;
        private readonly IPhotoService photoService;

        public CharacterService(ApplicationDbContext context, IPhotoService photoService)
        {
            this.context = context;
            this.photoService = photoService;
        }

        public async Task<List<CharacterSummaryDto>> GetMineAsync(string userId)
        {
            return await context.Characters
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .Select(c => new CharacterSummaryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    PortraitUrl = c.PortraitUrl,
                    ArchetypeName = c.Archetype.Name,
                    Level = c.Level
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<CharacterDetailsDto>> GetDetailsAsync(string characterId)
        {
            CharacterDetailsDto? details = await context.Characters
                .AsNoTracking()
                .Where(c => c.Id == characterId)
                .Select(c => new CharacterDetailsDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    Name = c.Name,
                    PortraitUrl = c.PortraitUrl,
                    ArchetypeId = c.ArchetypeId,
                    ArchetypeName = c.Archetype.Name,
                    Level = c.Level,
                    ExperiencePoints = c.ExperiencePoints,
                    AvailableStatPoints = c.AvailableStatPoints,
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (details == null)
            {
                return ServiceResult<CharacterDetailsDto>.NotFound(CharacterNotFound);
            }

            details.Items = await context.CharacterItems
                .AsNoTracking()
                .Where(ci => ci.CharacterId == characterId)
                .OrderBy(ci => ci.Item.Name)
                .Select(ci => new CharacterItemDto
                {
                    ItemId = ci.ItemId,
                    Name = ci.Item.Name,
                    Description = ci.Item.Description,
                    IsEquipped = ci.IsEquipped,
                    AcquiredAt = ci.AcquiredAt,
                    Bonuses = context.ItemAttributeBonus
                        .Where(b => b.ItemId == ci.ItemId)
                        .OrderBy(b => b.Stat.Name)
                        .Select(b => new ItemStatBonusDto
                        {
                            StatId = b.StatId,
                            StatName = b.Stat.Name,
                            BonusValue = b.BonusValue
                        })
                        .ToList()
                })
                .ToListAsync();

            // Equipment bonus per stat = sum of bonuses of the equipped items.
            Dictionary<string, int> equipmentBonuses = details.Items
                .Where(i => i.IsEquipped)
                .SelectMany(i => i.Bonuses)
                .GroupBy(b => b.StatId)
                .ToDictionary(g => g.Key, g => g.Sum(b => b.BonusValue));

            details.Stats = await context.CharacterStats
                .AsNoTracking()
                .Where(cs => cs.CharacterId == characterId)
                .OrderBy(cs => cs.Stat.Name)
                .Select(cs => new CharacterStatDto
                {
                    StatId = cs.StatId,
                    StatName = cs.Stat.Name,
                    Value = cs.Value
                })
                .ToListAsync();

            foreach (CharacterStatDto stat in details.Stats)
            {
                stat.EquipmentBonus = equipmentBonuses.GetValueOrDefault(stat.StatId);
            }

            return ServiceResult<CharacterDetailsDto>.Success(details);
        }

        public async Task<ServiceResult<CharacterDetailsDto>> CreateAsync(CharacterCreateDto dto, string userId)
        {
            bool archetypeIsActive = await context.Archetypes
                .AnyAsync(a => a.Id == dto.ArchetypeId && a.IsActive);

            if (!archetypeIsActive)
            {
                return ServiceResult<CharacterDetailsDto>.Invalid("The selected archetype does not exist.");
            }

            Character character = new Character
            {
                UserId = userId,
                Name = dto.Name.Trim(),
                ArchetypeId = dto.ArchetypeId
            };

            Dictionary<string, int> baseValues = await context.ArchetypeBaseStats
                .Where(b => b.ArchetypeId == dto.ArchetypeId)
                .ToDictionaryAsync(b => b.AttributeId, b => b.BaseValue);

            List<string> statIds = await context.Stats
                .Select(s => s.Id)
                .ToListAsync();

            // Every stat gets a row so points can be allocated to any of them later.
            IEnumerable<CharacterStat> characterStats = statIds.Select(statId => new CharacterStat
            {
                CharacterId = character.Id,
                StatId = statId,
                Value = baseValues.GetValueOrDefault(statId)
            });

            context.Characters.Add(character);
            context.CharacterStats.AddRange(characterStats);
            await context.SaveChangesAsync();

            return await GetDetailsAsync(character.Id);
        }

        public async Task<ServiceResult> UpdateAsync(string characterId, CharacterUpdateDto dto, string userId)
        {
            Character? character = await context.Characters.FindAsync(characterId);

            if (character == null)
            {
                return ServiceResult.NotFound(CharacterNotFound);
            }

            if (character.UserId != userId)
            {
                return ServiceResult.Forbidden(NotOwner);
            }

            character.Name = dto.Name.Trim();

            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<string>> SetPortraitAsync(string characterId, IFormFile file, string userId)
        {
            Character? character = await context.Characters.FindAsync(characterId);

            if (character == null)
            {
                return ServiceResult<string>.NotFound(CharacterNotFound);
            }

            if (character.UserId != userId)
            {
                return ServiceResult<string>.Forbidden(NotOwner);
            }

            ServiceResult<string> saved = await photoService.SaveAsync(file, PhotoKind.CharacterPortrait);
            if (!saved.Succeeded)
            {
                return saved;
            }

            string? oldPortraitUrl = character.PortraitUrl;
            character.PortraitUrl = saved.Value;

            try
            {
                await context.SaveChangesAsync();
            }
            catch
            {
                // Don't leave an orphaned file behind if the database update fails.
                photoService.Delete(saved.Value);
                throw;
            }

            // Only after the new URL is stored, so a failure never leaves the character without its old photo.
            photoService.Delete(oldPortraitUrl);

            return saved;
        }

        public async Task<ServiceResult> RemovePortraitAsync(string characterId, string userId)
        {
            Character? character = await context.Characters.FindAsync(characterId);

            if (character == null)
            {
                return ServiceResult.NotFound(CharacterNotFound);
            }

            if (character.UserId != userId)
            {
                return ServiceResult.Forbidden(NotOwner);
            }

            string? oldPortraitUrl = character.PortraitUrl;
            character.PortraitUrl = null;
            await context.SaveChangesAsync();

            photoService.Delete(oldPortraitUrl);

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> AllocateStatPointsAsync(string characterId, AllocateStatPointsDto dto, string userId)
        {
            Character? character = await context.Characters
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == characterId);

            if (character == null)
            {
                return ServiceResult.NotFound(CharacterNotFound);
            }

            if (character.UserId != userId)
            {
                return ServiceResult.Forbidden(NotOwner);
            }

            List<string> requestedStatIds = dto.Allocations.Select(a => a.StatId).ToList();

            if (requestedStatIds.Distinct().Count() != requestedStatIds.Count)
            {
                return ServiceResult.Invalid("Each stat may appear only once.");
            }

            // long: the sum of several int.MaxValue entries must not overflow.
            long totalPoints = dto.Allocations.Sum(a => (long)a.Points);

            if (totalPoints > character.AvailableStatPoints)
            {
                return ServiceResult.Invalid(
                    $"Not enough stat points: {totalPoints} requested, {character.AvailableStatPoints} available.");
            }

            HashSet<string> characterStatIds = (await context.CharacterStats
                .Where(cs => cs.CharacterId == characterId && requestedStatIds.Contains(cs.StatId))
                .Select(cs => cs.StatId)
                .ToListAsync())
                .ToHashSet();

            List<string> unknownStatIds = requestedStatIds.Where(id => !characterStatIds.Contains(id)).ToList();

            if (unknownStatIds.Count > 0)
            {
                return ServiceResult.Invalid("One or more stats do not exist on this character.");
            }

            int points = (int)totalPoints;

            await using var transaction = await context.Database.BeginTransactionAsync();

            // Conditional, atomic decrement: two requests at once cannot both spend the same points.
            int updated = await context.Characters
                .Where(c => c.Id == characterId && c.AvailableStatPoints >= points)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.AvailableStatPoints, c => c.AvailableStatPoints - points));

            if (updated == 0)
            {
                return ServiceResult.Conflict("Your stat points changed in the meantime. Reload and try again.");
            }

            foreach (StatPointAllocationDto allocation in dto.Allocations)
            {
                await context.CharacterStats
                    .Where(cs => cs.CharacterId == characterId && cs.StatId == allocation.StatId)
                    .ExecuteUpdateAsync(s => s.SetProperty(cs => cs.Value, cs => cs.Value + allocation.Points));
            }

            await transaction.CommitAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> SetItemEquippedAsync(string characterId, string itemId, bool isEquipped, string userId)
        {
            string? ownerId = await context.Characters
                .Where(c => c.Id == characterId)
                .Select(c => c.UserId)
                .FirstOrDefaultAsync();

            if (ownerId == null)
            {
                return ServiceResult.NotFound(CharacterNotFound);
            }

            if (ownerId != userId)
            {
                return ServiceResult.Forbidden(NotOwner);
            }

            CharacterItem? characterItem = await context.CharacterItems
                .FirstOrDefaultAsync(ci => ci.CharacterId == characterId && ci.ItemId == itemId);

            if (characterItem == null)
            {
                return ServiceResult.NotFound("This character does not have that item.");
            }

            characterItem.IsEquipped = isEquipped;
            await context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(string characterId, string userId)
        {
            Character? character = await context.Characters.FindAsync(characterId);

            if (character == null)
            {
                return ServiceResult.NotFound(CharacterNotFound);
            }

            if (character.UserId != userId)
            {
                return ServiceResult.Forbidden(NotOwner);
            }

            bool isInRunningCampaign = await context.CampaignMembers
                .AnyAsync(m => m.CharacterId == characterId
                    && m.Status == CampaignMemberStatus.Active
                    && m.Campaign.Status != CampaignStatus.Completed);

            if (isInRunningCampaign)
            {
                return ServiceResult.Conflict("Leave the campaigns this character plays in before deleting it.");
            }

            await using var transaction = await context.Database.BeginTransactionAsync();

            // CampaignMember.CharacterId and CampaignApplication.CharacterId are NoAction in the DB,
            // so both are handled here before the delete.
            // Memberships keep their snapshots as campaign history.
            await context.CampaignMembers
                .Where(m => m.CharacterId == characterId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.CharacterId, (string?)null));

            await context.CampaignApplications
                .Where(a => a.CharacterId == characterId)
                .ExecuteDeleteAsync();

            string? portraitUrl = character.PortraitUrl;

            // CharacterStats and CharacterItems are removed by cascade.
            context.Characters.Remove(character);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            // The file goes only once the delete is committed.
            photoService.Delete(portraitUrl);

            return ServiceResult.Success();
        }
    }
}
