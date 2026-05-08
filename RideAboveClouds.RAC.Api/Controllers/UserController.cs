using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Models.Identity;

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
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> Get(string id)
        {
            var response = await _userService.GetUserByIdAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<RegistrationResponse>> CreateUserBySuperAdmin([FromBody] CreateUserBySuperAdminRequest request)
        {
            var response = await _userService.CreateUserBySuperAdminAsync(request);
            return CreatedAtAction(nameof(Get), new {id = response}, response);
        }

        [HttpPatch("users/is-active")]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> ChangeIsActiveForUser([FromQuery] string userId, bool isActive)
        {
            await _userService.ChangeIsActiveForUserAsync(userId, isActive);
            return NoContent();
        }

        [HttpPatch("users/banned")]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> ChangeBannedForUser([FromQuery] string userId, bool isBanned)
        {
            await _userService.ChangeBannedForUserAsync(userId, isBanned);
            return NoContent();
        }

        [HttpPut]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateUserDto userDto)
        {
            await _userService.UpdateUserAsync(userDto);
            return NoContent();
        }

        [HttpDelete("{userId}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RemoveUser([FromRoute] string userId)
        {
            await _userService.DeleteUserAsync(userId);
            return NoContent();
        }
    }
}
