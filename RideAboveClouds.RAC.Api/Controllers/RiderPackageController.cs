using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiderPackageController : ControllerBase
    {
        private readonly IRiderPackageService _riderPackageService;

        public RiderPackageController(IRiderPackageService riderPackageService)
        {
            _riderPackageService = riderPackageService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<RiderPackageDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RiderPackageDto>>> GetAll()
        {
            return Ok(await _riderPackageService.GetAllRiderPackagesAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RiderPackageDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RiderPackageDto>> Get([FromRoute] int id)
        {
            return Ok(await _riderPackageService.GetRiderPackageByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post(CreateRiderPackageDto riderPackageDto)
        {
            var id = await _riderPackageService.AddRiderPackageAsync(riderPackageDto);
            return CreatedAtAction(nameof(Get), new { id }, riderPackageDto);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _riderPackageService.DeleteRiderPackageAsync(id);
            return NoContent();
        }
    }
}
