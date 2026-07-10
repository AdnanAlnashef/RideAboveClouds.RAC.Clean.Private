using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IRiderPackagePlanRepository : IGenericRepository<RiderPackagePlan>
    {
        Task<RiderPackagePlan> GetRiderPackagePlanByConfirmationCodeAsync(Guid codeConfirmation);
        Task<List<RiderPackagePlan>> GetAllActiveRiderPackagePlansAsync();
    }
}
