using Microsoft.AspNetCore.Identity;

namespace CampaignManager.Core.Services.Results
{
    // Outcome of an auth operation. Errors are safe to show to the user.
    public class AuthResult
    {
        public bool Succeeded { get; private init; }

        public IReadOnlyList<string> Errors { get; private init; } = [];

        public static AuthResult Success() => new() { Succeeded = true };

        public static AuthResult Failure(params string[] errors) => new() { Errors = errors };

        public static AuthResult Failure(IEnumerable<IdentityError> errors) =>
            new() { Errors = errors.Select(e => e.Description).ToList() };
    }
}
