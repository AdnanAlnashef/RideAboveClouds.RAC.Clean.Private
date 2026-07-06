using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IReportRepository : IGenericRepository<Report>
    {
        Task<List<Report>> GetAllReportsWithDetailsAsync();
        Task<Report> GetReportWithDetailsAsync(int id);
    }
}
