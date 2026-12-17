using System.Security.Claims;
using CampaignManager.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.API.Authorization
{
    // The account exists and has no deletion pending. During the 30-day grace period the user
    // can still sign in, but only to cancel the deletion, so gameplay endpoints refuse them.
    // Checked against the database on every request: the deletion can be requested in the
    // middle of a session, so a claim in the cookie would go stale.
    public class ActiveAccountRequirement : IAuthorizationRequirement
    {
    }

    public class ActiveAccountHandler : AuthorizationHandler<ActiveAccountRequirement>
    {
        private readonly ApplicationDbContext context;

        public ActiveAccountHandler(ApplicationDbContext context)
        {
            this.context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext authContext, ActiveAccountRequirement requirement)
        {
            string? userId = authContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return;
            }

            bool isActive = await context.Users
                .AnyAsync(u => u.Id == userId && u.DeletionRequestedAt == null);

            if (isActive)
            {
                authContext.Succeed(requirement);
            }
        }
    }
}
