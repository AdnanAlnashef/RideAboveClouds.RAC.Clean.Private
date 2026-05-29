using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IShopePackageRepository : IGenericRepository<ShopePackage>
    {
        Task<List<ShopePackage>> GetAllShopePackagesWithDetailsAsync();
        Task<ShopePackage> GetShopePackageWithDetailsByIdAsync(int id);
    }
}
