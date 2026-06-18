using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ISponsoringCompanyRepository : IGenericRepository<SponsoringCompany>
    {
        Task<List<SponsoringCompany>> GetAllCompaniesWithDetailsAsync();
        Task<SponsoringCompany> GetCompanyWithDetailsByIdAsync(int id);
        Task<SponsoringCompany> GetCompanyWithDetailsByUserIdAsync(int userId);
        Task<SponsoringCompany> GetCompanyByApplicationUserIdAsync(string applicationUserId);
    }
}
