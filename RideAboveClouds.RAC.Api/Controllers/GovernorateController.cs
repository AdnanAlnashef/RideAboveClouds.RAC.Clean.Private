using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GovernorateController : ControllerBase
    {
        private readonly IGovernorateService _governorateService;

        public GovernorateController(IGovernorateService overnorateService)
        {
            _governorateService = overnorateService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<GovernorateDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<GovernorateDto>>> GetAll()
        {
            var governorates = await _governorateService.GetAllGovernoratesAsync();

            return Ok(governorates);
        }
    }
}
