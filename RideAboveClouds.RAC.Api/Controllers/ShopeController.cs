using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopeController : ControllerBase
    {
        private readonly IShopeService _shopeService;

        public ShopeController(IShopeService shopeService)
        {
            _shopeService = shopeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ShopeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ShopeDto>>> GetAll()
        {
            return Ok(await _shopeService.GetAllShopesAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ShopeDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ShopeDto>> Get([FromRoute] int id)
        {
            return Ok(await _shopeService.GetShopeByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateShopeDto shope)
        {
            int id = await _shopeService.AddShopeAsync(shope);
            return CreatedAtAction(nameof(Get), new { id }, shope);
        }

        [HttpPut]
        [ProducesResponseType(400)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateShopeDto shope)
        {
            await _shopeService.UpdateShopeAsync(shope);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _shopeService.DeleteShopeAsync(id);
            return NoContent();
        }
    }
}
