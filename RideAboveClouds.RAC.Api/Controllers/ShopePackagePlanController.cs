using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopePackagePlanController : ControllerBase
    {
        private readonly IShopePackagePlanService _shopePackagePlanService;

        public ShopePackagePlanController(IShopePackagePlanService shopePackagePlanService)
        {
            _shopePackagePlanService = shopePackagePlanService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ShopePackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopePackagePlanDto>> GetAll()
        {
            return Ok(await _shopePackagePlanService.GetAllShopePackagePlansAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(List<ShopePackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopePackagePlanDto>> Get([FromRoute] int id)
        {
            return Ok(await _shopePackagePlanService.GetShopePackgePlanByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateShopePackagePlanDto shopePackagePlanDto)
        {
            int id = await _shopePackagePlanService.AddShopePackagePlanAsync(shopePackagePlanDto);
            return CreatedAtAction(nameof(Get), new { id }, shopePackagePlanDto);
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] bool isActive)
        {
            await _shopePackagePlanService.ChangeIsActiveShopePackagePlanAsync(id, isActive);
            return NoContent();
        }

        [HttpPut]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateShopePackagePlanDto updateShopePackagePlan)
        {
            await _shopePackagePlanService.UpdateShopePackagePlanAsync(updateShopePackagePlan);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _shopePackagePlanService.DeleteShopePackagePlanAsync(id);
            return NoContent();
        }
    }
}
