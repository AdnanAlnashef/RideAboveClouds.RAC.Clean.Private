using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class CompanyRepository : GenericRepository<SponsoringCompany>, ISponsoringCompanyRepository
    {
        public CompanyRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<SponsoringCompany>> GetAllCompaniesWithDetailsAsync()
        {
            var companies = await _context.SponsoringCompanies.Include(c => c.CompanyActor).ToListAsync();

            return companies;
        }

        public async Task<SponsoringCompany> GetCompanyWithDetailsByIdAsync(int id)
        {
            var company = await _context.SponsoringCompanies.Include(c => c.CompanyActor)
                .FirstOrDefaultAsync(c => c.Id == id);

            return company;
        }
    }
}
