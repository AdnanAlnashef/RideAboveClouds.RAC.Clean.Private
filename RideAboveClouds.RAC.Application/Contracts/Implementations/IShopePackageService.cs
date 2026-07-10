using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IShopePackageService
    {
        Task<int> AddShopePackageAsync(CreateShopePackageDto shopePackageDto);
        Task<List<ShopePackageDto>> GetAllShopePackagesAsync();
        Task<List<ShopePackageDto>> GetAllActiveShopePackagesByGovernorateAsync(int governorateId);
        Task<ShopePackageDto> GetShopePackageByIdAsync(int shopePackageId);
        Task DeleteShopePackageAsync(int shopePackageId);
    }
}
