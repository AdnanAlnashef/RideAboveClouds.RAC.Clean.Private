using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Authorize(Roles = "Administrator,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class PenaltyController : ControllerBase
    {
        private readonly IPenaltyService _penaltyService;

        public PenaltyController(IPenaltyService penaltyService)
        {
            _penaltyService = penaltyService;
        }


        [HttpGet]
        [ProducesResponseType(typeof(List<PenaltyDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PenaltyDto>>> GetAll()
        {
            return Ok(await _penaltyService.GetAllPenaltiesAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PenaltyDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PenaltyDto>> Get([FromRoute] int id)
        {
            return Ok(await _penaltyService.GetPenaltyByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreatePenaltyDto createPenaltyDto)
        {
            int id = await _penaltyService.AddPenaltyAsync(createPenaltyDto);
            return CreatedAtAction(nameof(Get), new { id }, createPenaltyDto);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _penaltyService.DeletePenaltyAsync(id);
            return NoContent();
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put([FromBody] UpdatePenaltyDto updatePenaltyDto)
        {
            await _penaltyService.UpdatePenaltyAsync(updatePenaltyDto);
            return NoContent();
        }
    }
}
