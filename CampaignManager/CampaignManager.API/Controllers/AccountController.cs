using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Photos;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // The signed-in user's own account. Players and admins alike; an account waiting for
    // deletion is refused (its only action will be cancelling the deletion).
    [Route("api/account")]
    [Authorize(Policy = Policies.ActiveAccount)]
    public class AccountController : ApiControllerBase
    {
        // Multipart framing on top of the photo itself.
        private const long PictureRequestLimit = PhotoService.MaxFileBytes + 64 * 1024;

        private readonly IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            return FromResult(await accountService.GetProfileAsync(UserId));
        }

        // Display name and bio. Returns the updated profile.
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            return FromResult(await accountService.UpdateProfileAsync(UserId, dto));
        }

        // multipart/form-data with one field named "file". Returns { "profilePictureUrl": "/uploads/..." }.
        [HttpPut("profile/picture")]
        [RequestSizeLimit(PictureRequestLimit)]
        [RequestFormLimits(MultipartBodyLengthLimit = PictureRequestLimit)]
        public async Task<IActionResult> SetProfilePicture(IFormFile file)
        {
            ServiceResult<string> result = await accountService.SetProfilePictureAsync(UserId, file);

            return result.Succeeded ? Ok(new { profilePictureUrl = result.Value }) : Error(result);
        }

        [HttpDelete("profile/picture")]
        public async Task<IActionResult> RemoveProfilePicture()
        {
            return FromResult(await accountService.RemoveProfilePictureAsync(UserId));
        }

        [HttpPost("password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            return FromResult(await accountService.ChangePasswordAsync(UserId, dto));
        }
    }
}
