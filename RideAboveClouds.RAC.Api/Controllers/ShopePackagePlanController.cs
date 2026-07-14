using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;
using Swashbuckle.AspNetCore.Annotations;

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

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<ShopePackagePlanDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopePackagePlanDto>> GetAll()
        {
            return Ok(await _shopePackagePlanService.GetAllShopePackagePlansAsync());
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ShopePackagePlanDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopePackagePlanDto>> Get([FromRoute] int id)
        {
            return Ok(await _shopePackagePlanService.GetShopePackgePlanByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateShopePackagePlanDto shopePackagePlanDto)
        {
            int id = await _shopePackagePlanService.AddShopePackagePlanAsync(shopePackagePlanDto);
            return CreatedAtAction(nameof(Get), new { id }, shopePackagePlanDto);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}/change-shope-package-plan-status")]
        [SwaggerOperation(OperationId = "ChangeShopePackagePlanStatus")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ChangeShopePackagePlanStatus([FromRoute] int id, [FromBody] bool isActive)
        {
            await _shopePackagePlanService
                .ChangeIsActiveShopePackagePlanAsync(id, isActive);

            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateShopePackagePlanDto updateShopePackagePlanDto)
        {
            await _shopePackagePlanService.UpdateShopePackagePlanAsync(updateShopePackagePlanDto);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _shopePackagePlanService.DeleteShopePackagePlanAsync(id);
            return NoContent();
        }
    }
}
