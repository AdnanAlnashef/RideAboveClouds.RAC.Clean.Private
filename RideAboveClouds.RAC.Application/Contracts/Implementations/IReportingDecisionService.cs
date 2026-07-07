using RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IReportingDecisionService
    {
        Task<List<ReportingDecisionDto>> GetAllReportingDecisionsAsync();
        Task<int> AddReportingDecisionAsync(CreateReportingDecisionDto reportingDecision);
        Task UpdateReportingDecisionAsync(UpdateReportingDecisionDto reportingDecision);
        Task DeleteReportingDecisionAsync(int id);
        Task<ReportingDecisionDto> GetReportingDecisionByIdAsync(int id);
    }
}
