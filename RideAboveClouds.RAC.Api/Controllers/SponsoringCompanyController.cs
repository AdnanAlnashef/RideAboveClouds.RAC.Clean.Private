using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;
using Swashbuckle.AspNetCore.Annotations;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class SponsoringCompanyController : ControllerBase
    {
        private readonly ISponsoringCompanyService _sponsoringCompanyService;

        public SponsoringCompanyController(ISponsoringCompanyService sponsoringCompanyService)
        {
            _sponsoringCompanyService = sponsoringCompanyService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<SponsoringCompanyDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SponsoringCompanyDto>>> GetAll()
        {
            return Ok(await _sponsoringCompanyService.GetAllCompaniesAsync());
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SponsoringCompanyDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SponsoringCompanyDto>> Get([FromRoute] int id)
        {
            return Ok(await _sponsoringCompanyService.GetCompanyByIdAsync(id));
        }

        [Authorize]
        [HttpGet("get-by-userId/{userId}")]
        [SwaggerOperation(OperationId = "GetCompanyByUserId")]
        [ProducesResponseType(typeof(SponsoringCompanyDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SponsoringCompanyDto>> GetByUserId([FromRoute] int userId)
        {
            return Ok(await _sponsoringCompanyService.GetCompanyByUserIdAsync(userId));
        }

        [Authorize]
        [HttpGet("get-by-applicationUserId/{applicationUserId}")]
        [SwaggerOperation(OperationId = "GetCompanyByApplicationUserId")]
        [ProducesResponseType(typeof(SponsoringCompanyDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SponsoringCompanyDto>> GetByUserId([FromRoute] string applicationUserId)
        {
            return Ok(await _sponsoringCompanyService.GetCompanyByApplicationUserId(applicationUserId));
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Company")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateSponsoringCompanyDto companyDto)
        {
            await _sponsoringCompanyService.UpdateCompanyAsync(companyDto);

            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _sponsoringCompanyService.DeleteCompanyAsync(id);

            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] bool isActive)
        {
            await _sponsoringCompanyService.AcceptAccountAsync(id, isActive);

            return NoContent();
        }
    }
}
