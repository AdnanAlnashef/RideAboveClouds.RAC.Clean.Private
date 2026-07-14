using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using Swashbuckle.AspNetCore.Annotations;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class TripController : ControllerBase
    {
        private readonly ITripService _tripService;

        public TripController(ITripService tripService)
        {
            _tripService = tripService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<TripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripDto>>> GetAll()
        {
            return Ok(await _tripService.GetAllTripsAsync());
        }

        [HttpGet("all-free")]
        [SwaggerOperation(OperationId = "GetAllFreeTrips")]
        [ProducesResponseType(typeof(List<TripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripDto>>> GetAllFreeTrips([FromQuery] int? governorateId = null)
        {
            return Ok(await _tripService.GetAllFreeAcceptedTripsAsync(governorateId));
        }

        [HttpGet("all-paid")]
        [SwaggerOperation(OperationId = "GetAllPaidTrips")]
        [ProducesResponseType(typeof(List<TripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripDto>>> GetAllPaidTrips([FromQuery] int? governorateId = null)
        {
            return Ok(await _tripService.GetAllPaidAcceptedTripsAsync(governorateId));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TripDto>> Get([FromRoute] int id)
        {
            return Ok(await _tripService.GetTripByIdAsync(id));
        }

        [HttpGet("completed-by-rider/{riderId}")]
        [SwaggerOperation(OperationId = "GetCompletedTripsByRider")]
        [ProducesResponseType(typeof(List<TripDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TripDto>>> GetCompletedTripsByRider([FromRoute] int riderId)
        {
            return Ok(await _tripService.GetCompletedTripsByRiderIdAsync(riderId));
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateTripDto trip, [FromQuery] SponsorshipLevel? sponsorshipLevel = null)
        {
            int id = await _tripService.AddTripAsync(trip, sponsorshipLevel);
            return CreatedAtAction(nameof(Get), new { id }, trip);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateTripDto trip)
        {
            await _tripService.UpdateTripAsync(trip);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _tripService.DeleteTripAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}/change-trip-status")]
        [SwaggerOperation(OperationId = "ChangeTripStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeTripStatus([FromRoute] int id, [FromQuery] bool status)
        {
            await _tripService.ChangeStatusTripAsync(id, status);
            return NoContent();
        }
    }
}
