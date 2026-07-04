using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    //[CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsInPaymentPointController : ControllerBase
    {
        private readonly IPaymentsInPaymentPointService _paymentsInPaymentPointService;

        public PaymentsInPaymentPointController(IPaymentsInPaymentPointService paymentsInPaymentPointService)
        {
            _paymentsInPaymentPointService = paymentsInPaymentPointService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint,Supervisor")]
        [HttpGet("subscriptions-trip")]
        [SwaggerOperation(OperationId = "GetAllSubscriptionsTrip")]
        [ProducesResponseType(typeof(List<SubscriptionTripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SubscriptionTripDto>>> GetAllSubscriptionsTrip()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithTripAsync();
            return Ok(subscriptionsTrip);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint,Supervisor")]
        [HttpGet("sponsorship-trip")]
        [SwaggerOperation(OperationId = "GetAllSponsorshipRequest")]
        [ProducesResponseType(typeof(List<SponsorshipRequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SponsorshipRequestDto>>> GetAllSponsorshipTrip()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSponsorshipRequestsAsync();
            return Ok(subscriptionsTrip);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint")]
        [HttpGet("rider-package")]
        [SwaggerOperation(OperationId = "GetAllRiderPackage")]
        [ProducesResponseType(typeof(List<RiderPackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackageDto>>> GetAllRiderPackage()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithRiderPackagePlanAsync();
            return Ok(subscriptionsTrip);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint")]
        [HttpGet("shop-package")]
        [SwaggerOperation(OperationId = "GetAllShopePackage")]
        [ProducesResponseType(typeof(List<ShopePackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopePackageDto>>> GetAllShopePackage()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithShopePackagePlanAsync();
            return Ok(subscriptionsTrip);
        }

        [Authorize(Roles = "PaymentPoint")]
        [HttpPost("trip")]
        [SwaggerOperation(OperationId = "PaymentForTrip")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubscriptionWithTrip([FromBody] CreatePaymentsInPaymentPointDto createPayments)
        {
            await _paymentsInPaymentPointService.PaymentForSubscriberTripAsync(createPayments);
            return Ok();
        }

        [Authorize(Roles = "PaymentPoint")]
        [HttpPost("sponsorship-trip")]
        [SwaggerOperation(OperationId = "PaymentForSponsorshipTrip")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PaymentForSponsorshipTrip([FromBody] CreatePaymentsInPaymentPointDto createPayments)
        {
            await _paymentsInPaymentPointService.PaymentForSponsorshipRequestAsync(createPayments);
            return Ok();
        }

        [Authorize(Roles = "PaymentPoint")]
        [HttpPost("shop-package")]
        [SwaggerOperation(OperationId = "PaymentForShopePackage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubscriptionWithShopePackage([FromBody] CreatePaymentsInPaymentPointDto createPayments)
        {
            await _paymentsInPaymentPointService.PaymentForShopePackageAsync(createPayments);
            return Ok();
        }

        [Authorize(Roles = "PaymentPoint")]
        [HttpPost("rider-package")]
        [SwaggerOperation(OperationId = "PaymentForRiderPackage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubscriptionWithRiderPakcage([FromBody] CreatePaymentsInPaymentPointDto createPayments)
        {
            await _paymentsInPaymentPointService.PaymentForRdierPackageAsync(createPayments);
            return Ok();
        }
    }
}
