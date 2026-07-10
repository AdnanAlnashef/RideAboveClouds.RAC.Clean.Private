using RideAboveClouds.RAC.Application.DTOs.DashboardDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IDashboardStatsService
    {
        Task<AdminDashboardStatsDto> GetAdminStatsAsync();
        Task<SupervisorDashboardStatsDto> GetSupervisorStatsAsync(int domainUserId);
        Task<PaymentPointDashboardStatsDto> GetPaymentPointStatsAsync(int domainUserId);
        Task<CompanyDashboardStatsDto> GetCompanyStatsAsync(int domainUserId);
    }
}
