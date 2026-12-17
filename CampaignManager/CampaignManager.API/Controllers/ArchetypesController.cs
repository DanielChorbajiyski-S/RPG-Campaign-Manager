using CampaignManager.API.Authorization;
using CampaignManager.Core.DTOs.Archetypes;
using CampaignManager.Core.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampaignManager.API.Controllers
{
    // Game data, readable by anyone (character creation, landing page).
    [Route("api/archetypes")]
    [AllowAnonymous]
    public class ArchetypesController : ApiControllerBase
    {
        private readonly IArchetypeService archetypeService;

        public ArchetypesController(IArchetypeService archetypeService)
        {
            this.archetypeService = archetypeService;
        }

        // GET api/archetypes                      active archetypes
        // GET api/archetypes?includeInactive=true admins only
        [HttpGet]
        public async Task<ActionResult<List<ArchetypeDto>>> GetAll(bool includeInactive = false)
        {
            if (includeInactive && !User.IsInRole(Roles.Admin))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { errors = new[] { "Only admins can see inactive archetypes." } });
            }

            return await archetypeService.GetAllAsync(activeOnly: !includeInactive);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ArchetypeDto>> GetById(string id)
        {
            ArchetypeDto? archetype = await archetypeService.GetByIdAsync(id);

            // Inactive ones stay hidden from everyone but admins.
            if (archetype == null || (!archetype.IsActive && !User.IsInRole(Roles.Admin)))
            {
                return NotFound(new { errors = new[] { "Archetype not found." } });
            }

            return archetype;
        }
    }
}
