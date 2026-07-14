using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Api.Middleware.Models;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Route("api/[controller]")]
    [ApiController]
    public class SupervisorMissionController : ControllerBase
    {
        private readonly ISupervisorMissionService _supervisorMissionService;

        public SupervisorMissionController(ISupervisorMissionService supervisorMissionService)
        {
            _supervisorMissionService = supervisorMissionService;
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor")]
        [HttpGet]
        [ProducesResponseType(typeof(List<SupervisorMissionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SupervisorMissionDto>>> GetAll()
        {
            return Ok(await _supervisorMissionService.GetAllSupervisorMissionsAsync());
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SupervisorMissionDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SupervisorMissionDto>> Get([FromRoute] int id)
        {
            return Ok(await _supervisorMissionService.GetSupervisorMissionByIdAsync(id));
        }

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] CreateSupervisorMissionDto dto)
        {
            int id = await _supervisorMissionService.AddSupervisorMissionAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, dto);
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor")]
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

        [Authorize(Roles = "Administrator,SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CustomValidationProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _supervisorMissionService.DeleteSupervisorMissionAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Administrator,SuperAdmin,Supervisor")]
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
