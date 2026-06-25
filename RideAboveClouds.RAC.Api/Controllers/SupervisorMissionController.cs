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
        private readonly ISupervisorMissionService _supervisorMissionService;

        public SupervisorMissionController(ISupervisorMissionService supervisorMissionService)
        {
            _supervisorMissionService = supervisorMissionService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<SupervisorMissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SupervisorMissionDto>>> GetAll()
        {
            return Ok(await _supervisorMissionService.GetAllSupervisorMissionsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SupervisorMissionDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SupervisorMissionDto>> Get([FromRoute] int id)
        {
            return Ok(await _supervisorMissionService.GetSupervisorMissionByIdAsync(id));
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateSupervisorMissionDto dto)
        {
            int id = await _supervisorMissionService.AddSupervisorMissionAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, dto);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put([FromBody] UpdateSuperMissionDto dto)
        {
            await _supervisorMissionService.UpdateSupervisorMissionAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _supervisorMissionService.DeleteSupervisorMissionAsync(id);
            return NoContent();
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeStatus([FromRoute] int id, [FromBody] bool status)
        {
            await _supervisorMissionService.ChangeStatusForSupervisorMissionAsync(id, status);
            return NoContent();
        }
    }
}
