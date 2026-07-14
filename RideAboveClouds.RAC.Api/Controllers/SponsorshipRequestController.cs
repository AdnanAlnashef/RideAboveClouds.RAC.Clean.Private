using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class SponsorshipRequestController : ControllerBase
    {
        private readonly ISponsorshipRequestService _sponsorshipRequestService;

        public SponsorshipRequestController(ISponsorshipRequestService sponsorshipRequestService)
        {
            _sponsorshipRequestService = sponsorshipRequestService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Company")]
        [HttpGet]
        [ProducesResponseType(typeof(List<SponsorshipRequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SponsorshipRequestDto>>> GetAll()
        {
            return Ok(await _sponsorshipRequestService.GetAllSponsorshipRequestsAsync());
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Company")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SponsorshipRequestDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SponsorshipRequestDto>> Get([FromRoute] int id)
        {
            return Ok(await _sponsorshipRequestService.GetSponsorshipRequestByIdAsync(id));
        }

        [Authorize(Roles = "Company,Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateSponsorshipRequestDto sponsorshipRequest)
        {
            int id = await _sponsorshipRequestService.AddSponsorshipRequestAsync(sponsorshipRequest);
            return CreatedAtAction(nameof(Get), new { id }, sponsorshipRequest);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateSponsorshipRequestDto sponsorshipRequest)
        {
            await _sponsorshipRequestService.UpdateSponsorshipRequestAsync(sponsorshipRequest);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _sponsorshipRequestService.DeleteSponsorshipRequestAsync(id);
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
            await _sponsorshipRequestService.ChangeStatusForSponsorshipRequestAsync(id, status);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint")]
        [HttpPatch("{id}/payment-status")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangePaymentStatus([FromRoute] int id, [FromBody] bool paymentStatus)
        {
            await _sponsorshipRequestService.ChangePaymentStatusForSponsorshipRequestAsync(id, paymentStatus);
            return NoContent();
        }
    }
}
