using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ISponsorshipRequestRepository : IGenericRepository<SponsorshipRequest>
    {
        Task<List<SponsorshipRequest>> GetAllSponsorshipRequestsWithDetailsAsync();
        Task<SponsorshipRequest> GetSponsorshipRequestWithDetailsByIdAsync(int id);
        Task<SponsorshipRequest> GetSponsorshipRequestByConfirmationCodeAsync(int userId, Guid code);
    }
}
