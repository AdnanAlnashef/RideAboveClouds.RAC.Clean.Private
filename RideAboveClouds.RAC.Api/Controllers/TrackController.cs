using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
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

        [HttpGet]
        [ProducesResponseType(typeof(List<TrackDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TrackDto>>> GetAll()
        {
            var tracks = await _trackService.GetllTracksAsync();
            return Ok(tracks);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TrackDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<TrackDto>> Get([FromRoute] int id)
        {
            return Ok(await _trackService.GetTrackByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] TrackDto track)
        {
            int id = await _trackService.AddTrackAsync(track);
            return CreatedAtAction(nameof(Get), new { id }, track);
        }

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
