using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class TrackController : ControllerBase
    {
        private readonly ITrackService _trackService;

        public TrackController(ITrackService trackService)
        {
            _trackService = trackService;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<TrackDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TrackDto>>> GetAll()
        {
            var tracks = await _trackService.GetllTracksAsync();
            return Ok(tracks);
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TrackDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TrackDto>> Get([FromRoute] int id)
        {
            return Ok(await _trackService.GetTrackByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] TrackDto track)
        {
            int id = await _trackService.AddTrackAsync(track);
            return CreatedAtAction(nameof(Get), new { id }, track);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpPut]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Put([FromBody] UpdateTrackDto track)
        {
            await _trackService.UpdateTrackAsync(track);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor,Company")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Remove([FromRoute] int id)
        {
            await _trackService.DeleteTrackAsync(id);
            return NoContent();
        }
    }
}
