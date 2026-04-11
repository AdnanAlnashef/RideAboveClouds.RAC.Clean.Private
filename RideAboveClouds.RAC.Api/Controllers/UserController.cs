using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Features.User.Commands.ChangeBannedForUser;
using RideAboveClouds.RAC.Application.Features.User.Commands.ChangeIsActiveForUser;
using RideAboveClouds.RAC.Application.Features.User.Commands.CreateUserBySuperAdmin;
using RideAboveClouds.RAC.Application.Features.User.Queries.GetUserDetails;
using RideAboveClouds.RAC.Application.Features.User.Queries.GetUsers;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "SuperAdmin,Administrator")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
           _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _mediator.Send(new GetUserListQuery());
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> Get(string id)
        {
            var response = await _mediator.Send(new GetUserDetailsQuery(id));
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<RegistrationResponse>> CreateUserBySuperAdmin([FromBody] CreateUserBySuperAdminCommand request)
        {
            var response = await _mediator.Send(request);
            return CreatedAtAction(nameof(Get), new {id = response}, response);
        }

        [HttpPatch("users/{userId}/is-active")]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> ChangeIsActiveForUser([FromBody] ChangeIsActiveForUserCommand request)
        {
            await _mediator.Send(request);
            return NoContent();
        }

        [HttpPatch("users/{userId}/banned")]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<ActionResult> ChangeBannedForUser([FromBody] ChangeBannedForUserCommand request)
        {
            await _mediator.Send(request);
            return NoContent();
        }
    }
}
