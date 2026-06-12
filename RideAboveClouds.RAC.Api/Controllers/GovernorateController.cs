using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class GovernorateController : ControllerBase
    {
        private readonly IGovernorateService _governorateService;

        public GovernorateController(IGovernorateService overnorateService)
        {
            _governorateService = overnorateService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<GovernorateDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<GovernorateDto>>> GetAll()
        {
            var governorates = await _governorateService.GetAllGovernoratesAsync();

            return Ok(governorates);
        }
        
        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GovernorateDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<GovernorateDto>> Get([FromRoute] int id)
        {
            var governorate = await _governorateService.GetGovernorateByIdAsync(id);

            return Ok(governorate);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateGovernorateDto governorate)
        {
            int id = await _governorateService.AddGovernorateAsync(governorate);
            return CreatedAtAction(nameof(Get), new { id }, governorate);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async  Task<IActionResult> Put([FromBody] GovernorateDto governorate)
        {
            await _governorateService.UpdateGovernorateAsync(governorate);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _governorateService.DeleteGovernorateAsync(id);
            return NoContent();
        }
    }
}
