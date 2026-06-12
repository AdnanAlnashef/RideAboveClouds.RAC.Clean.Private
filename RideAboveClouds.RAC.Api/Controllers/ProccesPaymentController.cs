using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class ProccesPaymentController : ControllerBase
    {
        private readonly IProccesPaymentService _proccesPaymentService;

        public ProccesPaymentController(IProccesPaymentService proccesPaymentService)
        {
            _proccesPaymentService = proccesPaymentService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet]
        [ProducesResponseType(typeof(List<ProccesPaymentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ProccesPaymentDto>>> GetAll()
        {
            return Ok(await _proccesPaymentService.GetAllProccessPaymentsAsync());
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProccesPaymentDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ProccesPaymentDto>> Get([FromRoute] int id)
        {
            return Ok(await _proccesPaymentService.GetProccesPaymentByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin,PaymentPoint")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateProccesPaymentDto paymentDto)
        {
            int id = await _proccesPaymentService.AddProccesPaymentAsync(paymentDto);
            return CreatedAtAction(nameof(id), new { id }, paymentDto);
        }
    }
}
