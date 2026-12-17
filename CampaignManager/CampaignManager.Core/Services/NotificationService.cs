using CampaignManager.Core.DTOs.Notifications;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignManager.Core.Services
{
    public class NotificationService : INotificationService
    {
        // Notification.Message is limited to 200 characters in the database.
        private const int MaxMessageLength = 200;

        private const string NotificationNotFound = "Notification not found.";

        private readonly ApplicationDbContext context;

        public NotificationService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<NotificationDto>> GetMineAsync(string userId, bool unreadOnly = false)
        {
            IQueryable<Notification> notifications = context.Notification
                .AsNoTracking()
                .Where(n => n.UserId == userId);

            if (unreadOnly)
            {
                notifications = notifications.Where(n => !n.IsRead);
            }

            return await notifications
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await context.Notification
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<ServiceResult> MarkAsReadAsync(string notificationId, string userId)
        {
            // Filtering by owner too: someone else's notification looks like a missing one.
            int updated = await context.Notification
                .Where(n => n.Id == notificationId && n.UserId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

            return updated == 0 ? ServiceResult.NotFound(NotificationNotFound) : ServiceResult.Success();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            await context.Notification
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }

        public async Task<ServiceResult> DeleteAsync(string notificationId, string userId)
        {
            int deleted = await context.Notification
                .Where(n => n.Id == notificationId && n.UserId == userId)
                .ExecuteDeleteAsync();

            return deleted == 0 ? ServiceResult.NotFound(NotificationNotFound) : ServiceResult.Success();
        }

        public void Add(string userId, string message)
        {
            if (message.Length > MaxMessageLength)
            {
                message = message[..(MaxMessageLength - 1)] + "…";
            }

            context.Notification.Add(new Notification
            {
                UserId = userId,
                Message = message
            });
        }
    }
}
