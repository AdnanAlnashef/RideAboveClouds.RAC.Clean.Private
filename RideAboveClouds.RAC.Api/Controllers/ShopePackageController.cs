using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopePackageController : ControllerBase
    {
        private readonly IShopePackageService _shopePackageService;

        public ShopePackageController(IShopePackageService shopePackageService)
        {
            _shopePackageService = shopePackageService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<ShopePackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopePackageDto>>> GetAll()
        {
            return Ok(await _shopePackageService.GetAllShopePackagesAsync());
        }

        [HttpGet("active/by-governorate/{governorateId:int}")]
        [SwaggerOperation(OperationId = "GetActiveShopePackagesByGovernorate")]
        [ProducesResponseType(typeof(List<ShopePackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopePackageDto>>> GetActiveByGovernorate([FromRoute] int governorateId)
        {
            return Ok(await _shopePackageService
                .GetAllActiveShopePackagesByGovernorateAsync(governorateId));
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ShopePackageDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopePackageDto>> Get([FromRoute] int id)
        {
            return Ok(await _shopePackageService.GetShopePackageByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateShopePackageDto plan)
        {
            int id = await _shopePackageService.AddShopePackageAsync(plan);
            return CreatedAtAction(nameof(Get), new { id }, plan);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _shopePackageService.DeleteShopePackageAsync(id);
            return NoContent();
        }
    }
}
