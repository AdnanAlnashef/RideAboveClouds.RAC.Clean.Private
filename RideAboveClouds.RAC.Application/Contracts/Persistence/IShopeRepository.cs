
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IShopeRepository : IGenericRepository<Shope>
    {
        Task<List<Shope>> GetAllShopesWithDetailsAsync();
        Task<Shope> GetShopeWithDetailsByIdAsync(int shopeId);
        Task<Shope> GetShopeWithDetailsByCodeAsync(Guid code);
    }
}
