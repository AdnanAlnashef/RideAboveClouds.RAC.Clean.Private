using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos;

namespace RideAboveClouds.RAC.Api.Controllers
{
    [CheckAccountStatus]
    [Authorize(Roles = "Administrator,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportingDecisionController : ControllerBase
    {
        private readonly IReportingDecisionService _reportingDecisionService;

        public ReportingDecisionController(IReportingDecisionService reportingDecisionService)
        {
            _reportingDecisionService = reportingDecisionService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<ReportingDecisionDto>))]
        public async Task<ActionResult<List<ReportingDecisionDto>>> GetAll()
        {
            var reportingDecisions = await _reportingDecisionService.GetAllReportingDecisionsAsync();
            return Ok(reportingDecisions);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReportingDecisionDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReportingDecisionDto>> GetById(int id)
        {
            var reportingDecision = await _reportingDecisionService.GetReportingDecisionByIdAsync(id);
            return Ok(reportingDecision);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(int))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> Create([FromBody] CreateReportingDecisionDto createDto)
        {
            var newId = await _reportingDecisionService.AddReportingDecisionAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = newId }, newId);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateReportingDecisionDto updateDto)
        {
            if (id != updateDto.Id)
            {
                return BadRequest("ID in the URL does not match ID in the body.");
            }

            await _reportingDecisionService.UpdateReportingDecisionAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            await _reportingDecisionService.DeleteReportingDecisionAsync(id);
            return NoContent();
        }
    }
}
