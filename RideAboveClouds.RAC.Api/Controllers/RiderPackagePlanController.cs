using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiderPackagePlanController : ControllerBase
    {
        private readonly IRiderPackagePlanService _riderPackagePlanService;

        public RiderPackagePlanController(IRiderPackagePlanService riderPackagePlanService)
        {
            _riderPackagePlanService = riderPackagePlanService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<RiderPackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackagePlanDto>>> GetAll()
        {
            return Ok(await _riderPackagePlanService.GetAllRiderPackagePlansAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RiderPackagePlanDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RiderPackagePlanDto>> Get(int id)
        {
            return Ok(await _riderPackagePlanService.GetRiderPackgePlanByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateRiderPackagePlanDto plan)
        {
            var id = await _riderPackagePlanService.AddRiderPackagePlanAsync(plan);
            return CreatedAtAction(nameof(Get), new { id }, plan);
        }

        [HttpPatch("{id}/change-Rider-package-plan-status")]
        [SwaggerOperation(OperationId = "ChangeRiderPackagePlanStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeRiderPackagePlanStatus([FromRoute] int id, [FromBody] bool isActive)
        {
            await _riderPackagePlanService.ChangeIsActiveRiderPackagePlanAsync(id, isActive);
            return NoContent();
        }

        [HttpPut]
        [ProducesResponseType(400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateRiderPackagePlanDto updateRiderPackagePlanDto)
        {
            await _riderPackagePlanService.UpdateRiderPackagePlanAsync(updateRiderPackagePlanDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _riderPackagePlanService.DeleteRiderPackagePlanAsync(id);
            return NoContent();
        }
    }
}
