using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IPenaltyRepository : IGenericRepository<Penalty>
    {
        Task<Penalty> GetPenaltyWithDetailsByIdAsync(int penaltyId);
        Task<List<Penalty>> GetAllPenaltiesWithDetailsAsync();
    }
}
