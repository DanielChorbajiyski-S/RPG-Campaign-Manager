using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace CampaignManager.Core.Services
{
    public class AuthService : IAuthService
    {
        private const string DefaultRole = "User";
        private const string InvalidLoginMessage = "Invalid email or password.";

        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly ApplicationDbContext context;

        public AuthService(  UserManager<User> userManager,
            SignInManager<User> signInManager,
            ApplicationDbContext context)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.context = context;
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            User user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                DisplayName = dto.DisplayName
            };

            await using var transaction = await context.Database.BeginTransactionAsync();

            
            IdentityResult result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return AuthResult.Failure(result.Errors);
            }

            result = await userManager.AddToRoleAsync(user, DefaultRole);
            if (!result.Succeeded)
            {
                return AuthResult.Failure(result.Errors);
            }

            await transaction.CommitAsync();

            await signInManager.SignInAsync(user, isPersistent: false);

            return AuthResult.Success();
        }

        public async Task<AuthResult> LoginAsync(LoginDto dto)
        {
            User? user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return AuthResult.Failure(InvalidLoginMessage);
            }

        
            var result = await signInManager.PasswordSignInAsync(
                user, dto.Password, isPersistent: false, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return AuthResult.Success();
            }

            if (result.IsLockedOut)
            {
                return AuthResult.Failure("Too many failed attempts. Try again later.");
            }

            if (result.RequiresTwoFactor)
            {
                // No 2FA login step exists yet; nobody can enable 2FA so far.
                return AuthResult.Failure("Two-factor authentication is required.");
            }

            return AuthResult.Failure(InvalidLoginMessage);
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<CurrentUserDto?> GetCurrentUserAsync(string userId)
        {
            User? user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            return new CurrentUserDto
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                DisplayName = user.DisplayName,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Roles = (await userManager.GetRolesAsync(user)).ToList(),
                DeletionRequestedAt = user.DeletionRequestedAt
            };
        }
    }
}
