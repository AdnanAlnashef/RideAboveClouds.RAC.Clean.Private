using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreaController : ControllerBase
    {
        private readonly IAreaService _areaService;

        public AreaController(IAreaService areaService)
        {
            _areaService = areaService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<AreaDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AreaDto>>> GetAll()
        {
            var areas = await _areaService.GetAllAreasAsync();

            return Ok(areas);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AreaDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<AreaDto>> Get([FromRoute] int id)
        {
            var area = await _areaService.GetAreaByIdAsync(id);

            return Ok(area);
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateAreaDto area)
        {
            int id = await _areaService.AddAreaAsync(area);
            return CreatedAtAction(nameof(Get), new { id }, area);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put([FromBody] AreaDto area)
        {
            await _areaService.UpdateAreaAsync(area);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _areaService.DeleteAreaAsync(id);
            return NoContent();
        }
    }
}
