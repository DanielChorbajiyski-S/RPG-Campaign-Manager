using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Photos;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CampaignManager.Core.Services
{
    public class AccountService : IAccountService
    {
        private const string UserNotFound = "The account was not found.";
        private const string DisplayNameRequired = "The display name cannot be empty.";
        private const string WrongPassword = "The current password is incorrect.";
        private const string LockedOut = "Too many failed attempts. Try again later.";

        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly IPhotoService photoService;

        public AccountService(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IPhotoService photoService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.photoService = photoService;
        }

        public async Task<ServiceResult<UserProfileDto>> GetProfileAsync(string userId)
        {
            User? user = await userManager.FindByIdAsync(userId);

            return user == null
                ? ServiceResult<UserProfileDto>.NotFound(UserNotFound)
                : ServiceResult<UserProfileDto>.Success(ToProfile(user));
        }

        public async Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            User? user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult<UserProfileDto>.NotFound(UserNotFound);
            }

            // [Required] lets "   " through; a name made of spaces would show as nothing.
            string displayName = dto.DisplayName.Trim();
            if (displayName.Length == 0)
            {
                return ServiceResult<UserProfileDto>.Invalid(DisplayNameRequired);
            }

            user.DisplayName = displayName;
            user.Bio = string.IsNullOrWhiteSpace(dto.Bio) ? null : dto.Bio.Trim();

            IdentityResult result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return ServiceResult<UserProfileDto>.Invalid(Describe(result));
            }

            return ServiceResult<UserProfileDto>.Success(ToProfile(user));
        }

        public async Task<ServiceResult<string>> SetProfilePictureAsync(string userId, IFormFile file)
        {
            User? user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult<string>.NotFound(UserNotFound);
            }

            ServiceResult<string> saved = await photoService.SaveAsync(file, PhotoKind.ProfilePicture);
            if (!saved.Succeeded)
            {
                return saved;
            }

            string? oldPictureUrl = user.ProfilePictureUrl;
            user.ProfilePictureUrl = saved.Value;

            IdentityResult result;
            try
            {
                result = await userManager.UpdateAsync(user);
            }
            catch
            {
                // Don't leave an orphaned file behind if the database update fails.
                photoService.Delete(saved.Value);
                throw;
            }

            if (!result.Succeeded)
            {
                photoService.Delete(saved.Value);
                return ServiceResult<string>.Invalid(Describe(result));
            }

            // Only after the new URL is stored, so a failure never leaves the user without their old picture.
            photoService.Delete(oldPictureUrl);

            return saved;
        }

        public async Task<ServiceResult> RemoveProfilePictureAsync(string userId)
        {
            User? user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult.NotFound(UserNotFound);
            }

            string? oldPictureUrl = user.ProfilePictureUrl;
            if (oldPictureUrl == null)
            {
                return ServiceResult.Success();
            }

            user.ProfilePictureUrl = null;

            IdentityResult result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return ServiceResult.Invalid(Describe(result));
            }

            photoService.Delete(oldPictureUrl);

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            User? user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult.NotFound(UserNotFound);
            }

            // Checked first with lockout on, the same as login: otherwise this form would be a way
            // to guess the password of a signed-in session without ever being locked out.
            SignInResult check = await signInManager.CheckPasswordSignInAsync(
                user, dto.CurrentPassword, lockoutOnFailure: true);

            if (check.IsLockedOut)
            {
                return ServiceResult.Invalid(LockedOut);
            }

            if (!check.Succeeded)
            {
                return ServiceResult.Invalid(WrongPassword);
            }

            IdentityResult result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
            {
                return ServiceResult.Invalid(Describe(result));
            }

            // Changing the password changes the security stamp. Re-issue this browser's cookie so it
            // stays signed in; cookies on other devices fail their next stamp check and sign out.
            await signInManager.RefreshSignInAsync(user);

            return ServiceResult.Success();
        }

        private static UserProfileDto ToProfile(User user) => new()
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            ProfilePictureUrl = user.ProfilePictureUrl,
            Bio = user.Bio,
            CreatedAt = user.CreatedAt,
            DeletionRequestedAt = user.DeletionRequestedAt
        };

        private static string[] Describe(IdentityResult result) =>
            result.Errors.Select(e => e.Description).ToArray();
    }
}
