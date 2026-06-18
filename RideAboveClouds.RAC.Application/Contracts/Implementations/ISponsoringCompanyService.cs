using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ISponsoringCompanyService
    {
        Task<List<SponsoringCompanyDto>> GetAllCompaniesAsync();
        Task<SponsoringCompanyDto> GetCompanyByIdAsync(int companyId);
        Task DeleteCompanyAsync(int companyId);
        Task UpdateCompanyAsync(UpdateSponsoringCompanyDto companyDto);
        Task AcceptAccountAsync(int companyId, bool isActive);
        Task<SponsoringCompanyDto> GetCompanyByUserIdAsync(int userId);
        Task<SponsoringCompanyDto> GetCompanyByApplicationUserId(string applicationUserId);
    }
}
