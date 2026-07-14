using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopeController : ControllerBase
    {
        private readonly IShopeService _shopeService;

        public ShopeController(IShopeService shopeService)
        {
            _shopeService = shopeService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<ShopeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopeDto>>> GetAll()
        {
            return Ok(await _shopeService.GetAllShopesAsync());
        }

        [HttpGet("all-by-governorate/{governorateId}")]
        [SwaggerOperation(OperationId = "GetAllByGovernorate")]
        [ProducesResponseType(typeof(List<ShopeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopeDto>>> GetAllByGovernorate([FromRoute] int governorateId)
        {
            return Ok(await _shopeService.GetAllShopesByGovernorateAsync(governorateId));
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ShopeDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopeDto>> Get([FromRoute] int id)
        {
            return Ok(await _shopeService.GetShopeByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Guid>> Post([FromBody] CreateShopeDto shope)
        {
            var code = await _shopeService.AddShopeAsync(shope);
            return Ok(code);
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateShopeDto shope)
        {
            await _shopeService.UpdateShopeAsync(shope);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _shopeService.DeleteShopeAsync(id);
            return NoContent();
        }

        [HttpGet("IsExists/{code}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> ShopeIsExists([FromRoute] Guid code)
        {
            return Ok(await _shopeService.ShopeIsExistsAsync(code));
        }

        [HttpGet("{code}/by-code")]
        [SwaggerOperation(OperationId = "GetShopeByCodeAsync")]
        [ProducesResponseType(typeof(ShopeDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopeDto>> GetShopeByCode([FromRoute] Guid code)
        {
            return Ok(await _shopeService.GetShopeByCodeAsync(code));
        }
    }
}
