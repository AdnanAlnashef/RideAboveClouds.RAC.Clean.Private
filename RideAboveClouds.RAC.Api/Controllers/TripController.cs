using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using Swashbuckle.AspNetCore.Annotations;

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

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TripDto>> Get([FromRoute] int id)
        {
            return Ok(await _tripService.GetTripByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateTripDto trip)
        {
            int id = await _tripService.AddTripAsync(trip);
            return CreatedAtAction(nameof(Get), new { id }, trip);
        }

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
