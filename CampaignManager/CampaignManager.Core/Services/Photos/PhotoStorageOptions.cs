namespace CampaignManager.Core.Services.Photos
{
    // Set in Program.cs. Uploaded photos live outside wwwroot and the source tree.
    public class PhotoStorageOptions
    {
        // Absolute folder on disk where photos are written.
        public string RootPath { get; set; } = string.Empty;

        // URL prefix the folder is served under, e.g. /uploads/portraits/<id>.webp
        public string RequestPath { get; set; } = "/uploads";
    }
}
