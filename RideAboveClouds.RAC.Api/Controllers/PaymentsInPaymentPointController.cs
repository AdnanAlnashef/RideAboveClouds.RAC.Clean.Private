using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsInPaymentPointController : ControllerBase
    {
        private readonly IPaymentsInPaymentPointService _paymentsInPaymentPointService;

        public PaymentsInPaymentPointController(IPaymentsInPaymentPointService paymentsInPaymentPointService)
        {
            _paymentsInPaymentPointService = paymentsInPaymentPointService;
        }

        [HttpGet("subscriptions-trip")]
        [SwaggerOperation(OperationId = "GetAllSubscriptionsTrip")]
        [ProducesResponseType(typeof(List<SubscriptionTripDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SubscriptionTripDto>>> GetAllSubscriptionsTrip()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithTripAsync();
            return Ok(subscriptionsTrip);
        }

        [HttpGet("rider-package")]
        [SwaggerOperation(OperationId = "GetAllRiderPackage")]
        [ProducesResponseType(typeof(List<RiderPackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackageDto>>> GetAllRiderPackage()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithRiderPackagePlanAsync();
            return Ok(subscriptionsTrip);
        }

        [HttpGet("shop-package")]
        [SwaggerOperation(OperationId = "GetAllShopePackage")]
        [ProducesResponseType(typeof(List<ShopePackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopePackageDto>>> GetAllShopePackage()
        {
            var subscriptionsTrip = await _paymentsInPaymentPointService.GetAllSubscribersWithShopePackagePlanAsync();
            return Ok(subscriptionsTrip);
        }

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
