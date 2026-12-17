using System.Security.Claims;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Shared plumbing: the signed-in user's id and one mapping from ServiceResult to HTTP.
    // Error bodies have the same shape as AuthController's: { "errors": [ ... ] }.
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        // Only used behind [Authorize], where the cookie always carries the id.
        protected string UserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("No signed-in user.");

        protected IActionResult FromResult(ServiceResult result) =>
            result.Succeeded ? NoContent() : Error(result);

        protected IActionResult FromResult<T>(ServiceResult<T> result) =>
            result.Succeeded ? Ok(result.Value) : Error(result);

        protected IActionResult Error(ServiceResult result)
        {
            var body = new { errors = result.Errors };

            return result.ErrorType switch
            {
                ServiceErrorType.NotFound => NotFound(body),
                // Not Forbid(): that goes through the cookie handler, which drops the body.
                ServiceErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
                ServiceErrorType.Conflict => Conflict(body),
                _ => BadRequest(body)
            };
        }
    }
}
