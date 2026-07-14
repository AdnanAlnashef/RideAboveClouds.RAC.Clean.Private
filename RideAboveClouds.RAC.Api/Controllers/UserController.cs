using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Models.Identity;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
           _userService = userService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetAll([FromBody] string? role)
        {
            var users = await _userService.GetUsersAsync(role);
            return Ok(users);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDto>> Get([FromRoute] int id)
        {
            var response = await _userService.GetUserByIdAsync(id);
            return Ok(response);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet("all/by-governorate/{adminId}")]
        [SwaggerOperation(OperationId = "GetAllUsersByGovernorate")]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetAllByGovernorate([FromRoute] string adminId, [FromBody] string? role)
        {
            var users = await _userService.GetAllUsersByGovernorateAdminAsync(adminId, role);
            return Ok(users);
        }

        [Authorize]
        [HttpGet("application-user/{applicationUserId}")]
        [SwaggerOperation(OperationId = "GetByApplicationUserId")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDto>> GetByApplicationUserId([FromRoute] string applicationUserId)
        {
            return Ok(await _userService.GetUserByApplicationUserAsync(applicationUserId));
        }

        [Authorize]
        [HttpGet("role/{userId}")]
        [SwaggerOperation(OperationId = "GetRoleByUserId")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<ActionResult<string>> GetRole([FromRoute] string userId)
        {
            return Ok(await _userService.GetRoleForUserAsync(userId));
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(typeof(RegistrationResponse), 201)]
        public async Task<ActionResult<RegistrationResponse>> CreateUserBySuperAdmin([FromBody] CreateUserBySuperAdminRequest request)
        {
            var userId = await _userService.CreateUserBySuperAdminAsync(request);

            var response = new RegistrationResponse { UserId = userId };

            return CreatedAtAction(nameof(GetByApplicationUserId), new { applicationUserId = userId }, response);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}/change-user-active-status")]
        [SwaggerOperation(OperationId = "ChangeUserActiveStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeUserActiveStatus([FromRoute] int id, [FromQuery] bool isActive)
        {
            await _userService.ChangeIsActiveForUserAsync(id, isActive);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{userId}/change-user-banned-status")]
        [SwaggerOperation(OperationId = "ChangeUserBannedStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeUserBannedStatus([FromRoute] int userId, [FromQuery] bool isBanned)
        {
            await _userService.ChangeBannedForUserAsync(userId, isBanned);
            return NoContent();
        }

        [Authorize]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateUserDto userDto)
        {
            await _userService.UpdateUserAsync(userDto);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{userId}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RemoveUser([FromRoute] int userId)
        {
            await _userService.DeleteUserAsync(userId);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet("first-100")]
        [SwaggerOperation(OperationId = "GetFirst100Users")]
        [ProducesResponseType(typeof(List<UserForMobileApplicationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserForMobileApplicationDto>>> GetFirst100()
        {
            var users = await _userService.GetFirst100UsersSortDescAsync();
            return Ok(users);
        }
    }
}
