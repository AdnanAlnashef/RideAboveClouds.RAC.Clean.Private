using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupervisorMissionController : ControllerBase
    {
        private readonly ISupervisorMissionService _SupervisorMissionService;

        public SupervisorMissionController(ISupervisorMissionService supervisorMissionService)
        {
            _SupervisorMissionService = supervisorMissionService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<SupervisorMissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SupervisorMissionDto>>> GetAll()
        {
            return Ok(await _SupervisorMissionService.GetAllSupervisorMissionsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SupervisorMissionDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SupervisorMissionDto>> Get([FromRoute] int id)
        {
            return Ok(await _SupervisorMissionService.GetSupervisorMissionByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateSupervisorMissionDto dto)
        {
            int id = await _SupervisorMissionService.AddSupervisorMissionAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, dto);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put([FromBody] UpdateSuperMissionDto dto)
        {
            await _SupervisorMissionService.UpdateSupervisorMissionAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _SupervisorMissionService.DeleteSupervisorMissionAsync(id);
            return NoContent();
        }
    }
}
