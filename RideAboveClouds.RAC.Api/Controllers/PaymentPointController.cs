using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentPointController : ControllerBase
    {
        private readonly IPaymentPointService _paymentPointService;

        public PaymentPointController(IPaymentPointService paymentPointService)
        {
            _paymentPointService = paymentPointService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<PaymentPointDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaymentPointDto>> GetAll()
        {
            return Ok(await _paymentPointService.GetAllPaymentPointsAsync());
        }

        [Authorize]
        [HttpGet("all-by-governorate/{governorateId}")]
        [SwaggerOperation(OperationId = "GetAllByGovernorate")]
        [ProducesResponseType(typeof(List<PaymentPointDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaymentPointDto>> GetAllByGovernorate([FromRoute] int governorateId)
        {
            return Ok(await _paymentPointService.GetAllPaymentPointsByGovernorateAsync(governorateId));
        }

        [Authorize]
        [HttpGet("active/by-governorate/{governorateId:int}")]
        [SwaggerOperation(OperationId = "GetActivePaymentPointsByGovernorate")]
        [ProducesResponseType(typeof(List<PaymentPointDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PaymentPointDto>>> GetAllActiveByGovernorate([FromRoute] int governorateId)
        {
            return Ok(await _paymentPointService
                .GetAllActivePaymentPointsByGovernorateAsync(governorateId));
        }

        [Authorize]
        [HttpGet("{id}")]
        [SwaggerOperation(OperationId = "GetPaymentPointById")]
        [ProducesResponseType(typeof(PaymentPointDto), StatusCodes.Status200OK)]
        public async Task<ActionResult> Get([FromRoute] int id)
        {
            return Ok(await _paymentPointService.GetPaymentPointByIdAsync(id));
        }

        [Authorize]
        [HttpGet("{userId}/by-user-id")]
        [SwaggerOperation(OperationId = "GetPaymentPointByUserId")]
        [ProducesResponseType(typeof(PaymentPointDto), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetByUserId([FromRoute] int userId)
        {
            return Ok(await _paymentPointService.GetPaymentPointByUserIdAsync(userId));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreatePaymentPointDto paymnetPoint)
        {
            int id = await _paymentPointService.CreatePaymentPointAsync(paymnetPoint);
            return CreatedAtAction(nameof(Get), new { id }, paymnetPoint);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdatePaymentPointDto paymentPoint)
        {
            await _paymentPointService.UdpdatePaymentPointAsync(paymentPoint);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _paymentPointService.DeletePaymentPointAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}/change-isActive-status")]
        [SwaggerOperation(OperationId = "ChangePointIsActiveStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeIsActivePoint([FromRoute] int id, [FromBody] bool isActive)
        {
            await _paymentPointService.ChangeIsActivePointAsync(id, isActive);
            return NoContent();
        }
    }
}
