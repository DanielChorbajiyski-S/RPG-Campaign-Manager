using CampaignManager.Core.DTOs.Notifications;
using CampaignManager.Core.Services.Results;

namespace CampaignManager.Core.Services.Contracts
{
    public interface INotificationService
    {
        // Newest first.
        Task<List<NotificationDto>> GetMineAsync(string userId, bool unreadOnly = false);

        Task<int> GetUnreadCountAsync(string userId);

        Task<ServiceResult> MarkAsReadAsync(string notificationId, string userId);

        Task MarkAllAsReadAsync(string userId);

        Task<ServiceResult> DeleteAsync(string notificationId, string userId);

        // For other services: stages a notification without saving, so it is stored in the
        // same SaveChanges (and transaction) as the action it is about.
        void Add(string userId, string message);
    }
}
