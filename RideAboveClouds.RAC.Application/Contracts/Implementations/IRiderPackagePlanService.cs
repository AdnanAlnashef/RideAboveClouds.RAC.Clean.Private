using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IRiderPackagePlanService
    {
        Task<int> AddRiderPackagePlanAsync(CreateRiderPackagePlanDto riderPackagePlan);
        Task UpdateRiderPackagePlanAsync(UpdateRiderPackagePlanDto updateRiderPackagePlan);
        Task DeleteRiderPackagePlanAsync(int planId);
        Task ChangeIsActiveRiderPackagePlanAsync(int planId, bool isActive);
        Task<RiderPackagePlanDto> GetRiderPackgePlanByIdAsync(int planId);
        Task<List<RiderPackagePlanDto>> GetAllRiderPackagePlansAsync();
        Task<List<RiderPackagePlanDto>> GetAllActiveRiderPackagePlansAsync();
    }
}
