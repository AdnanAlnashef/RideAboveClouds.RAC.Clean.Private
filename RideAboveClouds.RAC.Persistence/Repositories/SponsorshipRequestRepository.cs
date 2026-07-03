using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class SponsorshipRequestRepository : GenericRepository<SponsorshipRequest>, ISponsorshipRequestRepository
    {
        public SponsorshipRequestRepository(RACDatabaseContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SponsorshipRequest>> GetAllSponsorshipRequestsWithDetailsAsync()
        {
            return await _context.SponsorshipRequests
                .Include(x => x.SponsoringCompany).ThenInclude(c => c.CompanyActor)
                .Include(x => x.Trip).ThenInclude(t => t.User)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.StartingPoint)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.EndingPoint)
                .Include(x => x.Admin)
                .ToListAsync();
        }

        public async Task<SponsorshipRequest> GetSponsorshipRequestByConfirmationCodeAsync(int userId, Guid code)
        {
            return await _context.SponsorshipRequests
                .Include(x => x.SponsoringCompany).ThenInclude(c => c.CompanyActor)
                .Include(x => x.Trip).ThenInclude(t => t.User)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.StartingPoint)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.EndingPoint)
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x => x.Trip.User.Id == userId && x.Trip.ConfirmationCode == code);
        }

        public async Task<SponsorshipRequest> GetSponsorshipRequestWithDetailsByIdAsync(int id)
        {
            return await _context.SponsorshipRequests
                .Include(x => x.SponsoringCompany).ThenInclude(c => c.CompanyActor)
                .Include(x => x.Trip).ThenInclude(t => t.User)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.StartingPoint)
                .Include(x => x.Trip).ThenInclude(t => t.Track).ThenInclude(tr => tr.EndingPoint)
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
