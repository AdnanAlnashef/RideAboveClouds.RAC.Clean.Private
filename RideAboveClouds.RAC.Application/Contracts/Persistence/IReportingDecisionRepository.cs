using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IReportingDecisionRepository : IGenericRepository<ReportingDecision>
    {
        Task<List<ReportingDecision>> GetAllReportingDecisionsWithDetailsAsync();
        Task<ReportingDecision> GetReportingDecisionWithDetailsAsync(int id);
    }
}
