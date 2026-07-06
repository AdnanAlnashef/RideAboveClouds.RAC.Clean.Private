using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IBanRiderRequestRepository : IGenericRepository<BanRiderRequest>
    {
        Task<List<BanRiderRequest>> GetAllWithDetailsAsync();
        Task<BanRiderRequest> GetByIdWithDetailsAsync(int id);
    }
}
