using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Tags;
using CampaignManager.Core.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Game data, readable by anyone (campaign filters, landing page).
    [Route("api/tags")]
    [AllowAnonymous]
    public class TagsController : ApiControllerBase
    {
        private readonly ICampaignTagService tagService;

        public TagsController(ICampaignTagService tagService)
        {
            this.tagService = tagService;
        }

        // GET api/tags                      active tags
        // GET api/tags?includeInactive=true admins only
        [HttpGet]
        public async Task<ActionResult<List<CampaignTagDto>>> GetAll(bool includeInactive = false)
        {
            if (includeInactive && !User.IsInRole(Roles.Admin))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { errors = new[] { "Only admins can see inactive tags." } });
            }

            return await tagService.GetAllAsync(activeOnly: !includeInactive);
        }
    }
}
