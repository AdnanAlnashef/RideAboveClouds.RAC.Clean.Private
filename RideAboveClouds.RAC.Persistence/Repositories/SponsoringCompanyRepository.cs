using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class SponsoringCompanyRepository : GenericRepository<SponsoringCompany>, ISponsoringCompanyRepository
    {
        public SponsoringCompanyRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<SponsoringCompany>> GetAllCompaniesWithDetailsAsync()
        {
            var companies = await _context.SponsoringCompanies.Include(c => c.CompanyActor).ToListAsync();

            return companies;
        }

        public async Task<SponsoringCompany> GetCompanyByApplicationUserIdAsync(string applicationUserId)
        {
            return await _context.SponsoringCompanies.Include(c => c.CompanyActor)
                .FirstOrDefaultAsync(c => c.CompanyActor.ApplicationUserId == applicationUserId);
        }

        public async Task<SponsoringCompany> GetCompanyWithDetailsByIdAsync(int id)
        {
            var company = await _context.SponsoringCompanies.Include(c => c.CompanyActor)
                .FirstOrDefaultAsync(c => c.Id == id);

            return company;
        }

        public async Task<SponsoringCompany> GetCompanyWithDetailsByUserIdAsync(int userId)
        {
            var company = await _context.SponsoringCompanies.Include(c => c.CompanyActor)
                .FirstOrDefaultAsync(c => c.CompanyActorId == userId);

            return company;
        }
    }
}
