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
    //[Authorize(Roles = "SuperAdmin,Administrator")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
           _userService = userService;
        }

        [CheckAccountStatus]
        [HttpGet]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDto>> Get([FromRoute] int id)
        {
            var response = await _userService.GetUserByIdAsync(id);
            return Ok(response);
        }

        [HttpGet("application-user/{applicationUserId}")]
        [SwaggerOperation(OperationId = "GetByApplicationUserId")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDto>> GetByApplicationUserId([FromRoute] string applicationUserId)
        {
            return Ok(await _userService.GetUserByApplicationUserAsync(applicationUserId));
        }

        [HttpPost]
        [ProducesResponseType(typeof(RegistrationResponse), 201)]
        public async Task<ActionResult<RegistrationResponse>> CreateUserBySuperAdmin([FromBody] CreateUserBySuperAdminRequest request)
        {
            var userId = await _userService.CreateUserBySuperAdminAsync(request);

            var response = new RegistrationResponse { UserId = userId };

            return CreatedAtAction(nameof(Get), new { id = userId }, response);
        }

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

        [HttpDelete("{userId}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RemoveUser([FromRoute] int userId)
        {
            await _userService.DeleteUserAsync(userId);
            return NoContent();
        }
    }
}
