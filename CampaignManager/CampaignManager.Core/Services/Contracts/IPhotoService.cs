using CampaignManager.Core.Services.Photos;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Http;

namespace CampaignManager.Core.Services.Contracts
{
    public interface IPhotoService
    {
        // Validates the upload, re-encodes it as a fresh WebP image and stores it.
        // Returns the public URL to put in User.ProfilePictureUrl / Character.PortraitUrl.
        Task<ServiceResult<string>> SaveAsync(IFormFile file, PhotoKind kind);

        // Deletes a photo previously returned by SaveAsync. Anything else (null, a foreign URL,
        // a path outside the photo folder) is ignored.
        void Delete(string? url);
    }
}
