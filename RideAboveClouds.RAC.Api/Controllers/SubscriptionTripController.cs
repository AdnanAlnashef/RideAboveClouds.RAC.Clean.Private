using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionTripController : ControllerBase
    {
        private readonly ISubscriptionTripService _subscriptionTripService;

        public SubscriptionTripController(ISubscriptionTripService subscriptionTripService)
        {
            _subscriptionTripService = subscriptionTripService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,PaymentPoint")]
        [HttpGet]
        [ProducesResponseType(typeof(List<SubscriptionTripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SubscriptionTripDto>>> GetAll()
        {
            return Ok(await _subscriptionTripService.GetAllSubscriptionTripsAsync());
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,PaymentPoint,Rider")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SubscriptionTripDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SubscriptionTripDto>> Get([FromRoute] int id)
        {
            return Ok(await _subscriptionTripService.GetSubscriptionTripByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Rider")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _subscriptionTripService.DeleteSubscriptionTripAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Rider")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateSubscriptionTripDto subscriptionTripDto)
        {
            int id = await _subscriptionTripService.AddSubscriptionTripAsync(subscriptionTripDto);
            return CreatedAtAction(nameof(Get), new { id }, subscriptionTripDto);
        }
    }
}
