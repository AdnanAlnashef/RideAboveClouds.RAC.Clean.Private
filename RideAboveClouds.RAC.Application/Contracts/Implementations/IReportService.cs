using RideAboveClouds.RAC.Application.DTOs.ReportDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IReportService
    {
        Task<List<ReportDto>> GetAllReportsAsync();
        Task<int> AddReportAsync(CreateReportDto report);
        Task UpdateReportAsync(UpdateReportDto report);
        Task DeleteReportAsync(int id);
        Task<ReportDto> GetReportByIdAsync(int id);
    }
}
