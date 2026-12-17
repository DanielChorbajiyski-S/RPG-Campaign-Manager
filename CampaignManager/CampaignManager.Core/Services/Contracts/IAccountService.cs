using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Http;

namespace CampaignManager.Core.Services.Contracts
{
    // The signed-in user's own account: profile, profile picture and password.
    public interface IAccountService
    {
        Task<ServiceResult<UserProfileDto>> GetProfileAsync(string userId);

        Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto);

        // Returns the new picture's URL.
        Task<ServiceResult<string>> SetProfilePictureAsync(string userId, IFormFile file);

        Task<ServiceResult> RemoveProfilePictureAsync(string userId);

        Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    }
}
