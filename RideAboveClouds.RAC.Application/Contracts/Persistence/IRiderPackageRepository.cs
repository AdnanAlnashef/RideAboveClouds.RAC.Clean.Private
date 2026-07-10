using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IRiderPackageRepository : IGenericRepository<RiderPackage>
    {
        Task<List<RiderPackage>> GetAllRiderPackagesWithDetailsAsync();
        Task<List<RiderPackage>> GetAllActiveRiderPackagesWithDetailsAsync();
        Task<RiderPackage> GetRiderPackageWithDetailsByIdAsync(int id);
        Task<RiderPackage> GetRiderPackageByConfirmationCodeAsync(int riderId, Guid codeConfirmation);
        Task<RiderPackage> GetRiderPackageByRiderIdAsync(int riderId);
    }
}
