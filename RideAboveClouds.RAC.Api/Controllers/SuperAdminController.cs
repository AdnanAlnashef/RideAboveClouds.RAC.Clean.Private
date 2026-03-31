using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperAdminController : ControllerBase
    {
        private readonly ISuperAdminService _superAdminService;

        public SuperAdminController(ISuperAdminService superAdminService)
        {
            _superAdminService = superAdminService;
        }

        [HttpPost("users")]
        public async Task<ActionResult<RegistrationResponse>> CreateUserBySuperAdmin([FromBody] CreateUserBySuperAdminRequest request)
        {
            return Ok(await _superAdminService.CreateUserBySuperAdmin(request));
        }

        [HttpPatch("users/{userId}/is-active")]
        public async Task<ActionResult> ChangeIsActiveForUser(string userId, bool isActive)
        {
            await _superAdminService.ChangeIsActiveForUser(userId, isActive);
            return NoContent();
        }

        [HttpPatch("users/{userId}/banned")]
        public async Task<ActionResult> ChangeBannedForUser(string userId, bool banned)
        {
            await _superAdminService.ChangeBannedForUser(userId, banned);
            return NoContent();
        }
    }
}
