using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Notifications;
using CampaignManager.Core.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Players only, and always the signed-in user's own notifications:
    // the service filters by owner, so someone else's id behaves like a missing one.
    [Route("api/notifications")]
    [Authorize(Policy = Policies.Player)]
    public class NotificationsController : ApiControllerBase
    {
        private readonly INotificationService notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            this.notificationService = notificationService;
        }

        // GET api/notifications?unreadOnly=true
        [HttpGet]
        public async Task<ActionResult<List<NotificationDto>>> GetMine(bool unreadOnly = false)
        {
            return await notificationService.GetMineAsync(UserId, unreadOnly);
        }

        // For the badge in the top bar: { "count": 3 }
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            return Ok(new { count = await notificationService.GetUnreadCountAsync(UserId) });
        }

        [HttpPost("{id}/read")]
        public async Task<IActionResult> MarkAsRead(string id)
        {
            return FromResult(await notificationService.MarkAsReadAsync(id, UserId));
        }

        [HttpPost("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            await notificationService.MarkAllAsReadAsync(UserId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            return FromResult(await notificationService.DeleteAsync(id, UserId));
        }
    }
}
