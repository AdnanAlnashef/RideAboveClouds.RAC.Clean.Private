using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class TripRequestController : ControllerBase
    {
        private readonly ITripRequestService _tripRequestService;

        public TripRequestController(ITripRequestService tripRequestService)
        {
            _tripRequestService = tripRequestService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<TripRequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripRequestDto>>> GetAll()
        {
            return Ok(await _tripRequestService.GetAllTripRequestsAsync());
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TripRequestDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TripRequestDto>> Get([FromRoute] int id)
        {
            return Ok(await _tripRequestService.GetTripRequestByIdAsync(id));
        }

        [Authorize(Roles = "Rider")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateTripRequestDto tripRequest)
        {
            int id = await _tripRequestService.AddTripRequestAsync(tripRequest);
            return CreatedAtAction(nameof(Get), new { id }, tripRequest);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateTripRequestDto tripRequest)
        {
            await _tripRequestService.UpdateTripRequestAsync(tripRequest);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _tripRequestService.DeleteTripRequestAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeStatus([FromRoute] int id, [FromBody] bool status)
        {
            await _tripRequestService.ChangeStatusForTripRequestAsync(id, status);
            return NoContent();
        }
    }
}
