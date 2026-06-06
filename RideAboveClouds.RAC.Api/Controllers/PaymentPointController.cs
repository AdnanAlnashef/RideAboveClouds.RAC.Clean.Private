using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentPointController : ControllerBase
    {
        private readonly IPaymentPointService _paymentPointService;

        public PaymentPointController(IPaymentPointService paymentPointService)
        {
            _paymentPointService = paymentPointService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PaymentPointDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaymentPointDto>> GetAll()
        {
            return Ok(await _paymentPointService.GetAllPaymentPointsAsync());
        }

        [HttpGet("{id}")]
        [SwaggerOperation(OperationId = "GetPaymentPointById")]
        [ProducesResponseType(typeof(PaymentPointDto), StatusCodes.Status200OK)]
        public async Task<ActionResult> Get([FromRoute] int id)
        {
            return Ok(await _paymentPointService.GetPaymentPointByIdAsync(id));
        }

        [HttpGet("{userId}/by-user-id")]
        [SwaggerOperation(OperationId = "GetPaymentPointByUserId")]
        [ProducesResponseType(typeof(PaymentPointDto), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetByUserId([FromRoute] int userId)
        {
            return Ok(await _paymentPointService.GetPaymentPointByUserIdAsync(userId));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreatePaymentPointDto paymnetPoint)
        {
            int id = await _paymentPointService.CreatePaymentPointAsync(paymnetPoint);
            return CreatedAtAction(nameof(Get), new { id }, paymnetPoint);
        }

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

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _paymentPointService.DeletePaymentPointAsync(id);
            return NoContent();
        }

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
