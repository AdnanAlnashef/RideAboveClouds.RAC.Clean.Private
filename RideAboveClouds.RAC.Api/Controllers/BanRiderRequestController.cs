using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class BanRiderRequestController : ControllerBase
    {
        private readonly IBanRiderRequestService _banRiderRequestService;

        public BanRiderRequestController(IBanRiderRequestService banRiderRequestService)
        {
            _banRiderRequestService = banRiderRequestService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<BanRiderRequestDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BanRiderRequestDto>>> GetAll()
        {
            return Ok(await _banRiderRequestService.GetAllBanRequestsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BanRiderRequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BanRiderRequestDto>> Get([FromRoute] int id)
        {
            return Ok(await _banRiderRequestService.GetBanRequestByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateBanRiderRequestDto requestDto)
        {
            int id = await _banRiderRequestService.CreateBanRequestAsync(requestDto);
            return CreatedAtAction(nameof(Get), new { id }, requestDto);
        }

        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateBanRiderRequestDto requestDto)
        {
            await _banRiderRequestService.UpdateBanRequestAsync(requestDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _banRiderRequestService.DeleteBanRequestAsync(id);
            return NoContent();
        }
    }
}
