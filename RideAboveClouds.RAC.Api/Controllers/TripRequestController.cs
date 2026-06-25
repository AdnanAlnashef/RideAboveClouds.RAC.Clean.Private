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

        [HttpGet]
        [ProducesResponseType(typeof(List<TripRequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripRequestDto>>> GetAll()
        {
            return Ok(await _tripRequestService.GetAllTripRequestsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TripRequestDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TripRequestDto>> Get([FromRoute] int id)
        {
            return Ok(await _tripRequestService.GetTripRequestByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateTripRequestDto tripRequest)
        {
            int id = await _tripRequestService.AddTripRequestAsync(tripRequest);
            return CreatedAtAction(nameof(Get), new { id }, tripRequest);
        }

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

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _tripRequestService.DeleteTripRequestAsync(id);
            return NoContent();
        }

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
