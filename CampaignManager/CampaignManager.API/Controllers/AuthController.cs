using System.Security.Claims;
using CampaignManager.Core.DTOs.Account;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            AuthResult result = await authService.RegisterAsync(dto);

            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors });
            }

            return NoContent();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            AuthResult result = await authService.LoginAsync(dto);

            if (!result.Succeeded)
            {
                return Unauthorized(new { errors = result.Errors });
            }

            return NoContent();
        }

        // Any signed-in account, including admins and accounts waiting for deletion:
        // the client needs to know who it is talking to in every case.
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            CurrentUserDto? currentUser = userId == null ? null : await authService.GetCurrentUserAsync(userId);

            if (currentUser == null)
            {
                // The cookie points at an account that no longer exists.
                await authService.LogoutAsync();
                return Unauthorized();
            }

            return Ok(currentUser);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await authService.LogoutAsync();

            return NoContent();
        }
    }
}
