using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.TripReviewDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class TripReviewController : ControllerBase
    {
        private readonly ITripReviewService _tripReviewService;

        public TripReviewController(ITripReviewService tripReviewService)
        {
            _tripReviewService = tripReviewService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<TripReviewDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripReviewDto>>> GetAll()
        {
            return Ok(await _tripReviewService.GetAllTripReviewsAsync());
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TripReviewDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TripReviewDto>> Get([FromRoute] int id)
        {
            return Ok(await _tripReviewService.GetTripReviewByIdAsync(id));
        }

        [Authorize(Roles = "Rider")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateTripReviewDto tripReview)
        {
            int id = await _tripReviewService.AddTripReviewAsync(tripReview);
            return CreatedAtAction(nameof(Get), new { id }, tripReview);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Rider")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateTripReviewDto tripReview)
        {
            await _tripReviewService.UpdateTripReviewAsync(tripReview);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Rider")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _tripReviewService.DeleteTripReviewAsync(id);
            return NoContent();
        }
    }
}
