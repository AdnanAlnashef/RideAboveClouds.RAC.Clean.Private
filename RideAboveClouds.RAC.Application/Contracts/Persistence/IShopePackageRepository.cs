using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IShopePackageRepository : IGenericRepository<ShopePackage>
    {
        Task<List<ShopePackage>> GetAllShopePackagesWithDetailsAsync();
        Task<List<ShopePackage>> GetAllActiveShopePackagesByGovernorateAsync(int governorateId);
        Task<ShopePackage> GetShopePackageWithDetailsByIdAsync(int id);
        Task<ShopePackage> GetShopePackageByConfirmationCodeAsync(int userId, Guid codeConfirmation);
    }
}
