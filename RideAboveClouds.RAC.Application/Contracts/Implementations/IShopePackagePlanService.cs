using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IShopePackagePlanService
    {
        Task<int> AddShopePackagePlanAsync(CreateShopePackagePlanDto shopePackagePlan);
        Task UpdateShopePackagePlanAsync(UpdateShopePackagePlanDto updateShopePackagePlan);
        Task DeleteShopePackagePlanAsync(int planId);
        Task ChangeIsActiveShopePackagePlanAsync(int planId, bool isActive);
        Task<ShopePackagePlanDto> GetShopePackgePlanByIdAsync(int planId);
        Task<List<ShopePackagePlanDto>> GetAllShopePackagePlansAsync();
    }
}
