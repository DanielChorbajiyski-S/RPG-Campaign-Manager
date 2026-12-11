using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    public interface IAuthService
    {
        
        Task<AuthResult> RegisterAsync(RegisterDto dto);

        Task<AuthResult> LoginAsync(LoginDto dto);

        Task LogoutAsync();
    }
}
