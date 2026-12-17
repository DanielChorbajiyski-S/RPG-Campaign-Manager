using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Characters;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Photos;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Players only. Reading any character is allowed (GMs review applicants' characters);
    // every change is limited to the owner by the service.
    [Route("api/characters")]
    [Authorize(Policy = Policies.Player)]
    public class CharactersController : ApiControllerBase
    {
        // Multipart framing on top of the photo itself.
        private const long PortraitRequestLimit = PhotoService.MaxFileBytes + 64 * 1024;

        private readonly ICharacterService characterService;

        public CharactersController(ICharacterService characterService)
        {
            this.characterService = characterService;
        }

        // The signed-in user's characters.
        [HttpGet]
        public async Task<ActionResult<List<CharacterSummaryDto>>> GetMine()
        {
            return await characterService.GetMineAsync(UserId);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            return FromResult(await characterService.GetDetailsAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CharacterCreateDto dto)
        {
            ServiceResult<CharacterDetailsDto> result = await characterService.CreateAsync(dto, UserId);

            return result.Succeeded
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : Error(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, CharacterUpdateDto dto)
        {
            return FromResult(await characterService.UpdateAsync(id, dto, UserId));
        }

        [HttpPost("{id}/stat-points")]
        public async Task<IActionResult> AllocateStatPoints(string id, AllocateStatPointsDto dto)
        {
            return FromResult(await characterService.AllocateStatPointsAsync(id, dto, UserId));
        }

        // multipart/form-data with one field named "file". Returns { "portraitUrl": "/uploads/..." }.
        [HttpPut("{id}/portrait")]
        [RequestSizeLimit(PortraitRequestLimit)]
        [RequestFormLimits(MultipartBodyLengthLimit = PortraitRequestLimit)]
        public async Task<IActionResult> SetPortrait(string id, IFormFile file)
        {
            ServiceResult<string> result = await characterService.SetPortraitAsync(id, file, UserId);

            return result.Succeeded ? Ok(new { portraitUrl = result.Value }) : Error(result);
        }

        [HttpDelete("{id}/portrait")]
        public async Task<IActionResult> RemovePortrait(string id)
        {
            return FromResult(await characterService.RemovePortraitAsync(id, UserId));
        }

        [HttpPost("{id}/items/{itemId}/equip")]
        public async Task<IActionResult> Equip(string id, string itemId)
        {
            return FromResult(await characterService.SetItemEquippedAsync(id, itemId, true, UserId));
        }

        [HttpPost("{id}/items/{itemId}/unequip")]
        public async Task<IActionResult> Unequip(string id, string itemId)
        {
            return FromResult(await characterService.SetItemEquippedAsync(id, itemId, false, UserId));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            return FromResult(await characterService.DeleteAsync(id, UserId));
        }
    }
}
