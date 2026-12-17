using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    public interface IAuthService
    {
        
        Task<AuthResult> RegisterAsync(RegisterDto dto);

        Task<AuthResult> LoginAsync(LoginDto dto);

        Task LogoutAsync();

        // null when the user no longer exists (e.g. deleted while the cookie was still valid).
        Task<CurrentUserDto?> GetCurrentUserAsync(string userId);
    }
}
