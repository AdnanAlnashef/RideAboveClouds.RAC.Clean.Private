using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class RiderPackagePlanController : ControllerBase
    {
        private readonly IRiderPackagePlanService _riderPackagePlanService;

        public RiderPackagePlanController(IRiderPackagePlanService riderPackagePlanService)
        {
            _riderPackagePlanService = riderPackagePlanService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<RiderPackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackagePlanDto>>> GetAll()
        {
            return Ok(await _riderPackagePlanService.GetAllRiderPackagePlansAsync());
        }

        [Authorize]
        [HttpGet("all-active")]
        [SwaggerOperation(OperationId = "GetAllActiveRiderPackagePlansAsync")]
        [ProducesResponseType(typeof(List<RiderPackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackagePlanDto>>> GetAllActive()
        {
            return Ok(await _riderPackagePlanService.GetAllActiveRiderPackagePlansAsync());
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RiderPackagePlanDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RiderPackagePlanDto>> Get(int id)
        {
            return Ok(await _riderPackagePlanService.GetRiderPackgePlanByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateRiderPackagePlanDto plan)
        {
            var id = await _riderPackagePlanService.AddRiderPackagePlanAsync(plan);
            return CreatedAtAction(nameof(Get), new { id }, plan);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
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

        [Authorize(Roles = "Administrator,SuperAdmin")]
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

        [Authorize(Roles = "Administrator,SuperAdmin")]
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
