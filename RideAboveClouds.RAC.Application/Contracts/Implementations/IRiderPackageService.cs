using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IRiderPackageService
    {
        Task<List<RiderPackageDto>> GetAllRiderPackagesAsync();
        Task<List<RiderPackageDto>> GetAllActiveRiderPackagesAsync();
        Task<RiderPackageDto> GetRiderPackageByIdAsync(int riderPackageId);
        Task<int> AddRiderPackageAsync(CreateRiderPackageDto riderPackageDto);
        Task DeleteRiderPackageAsync(int riderPackageId);
    }
}
