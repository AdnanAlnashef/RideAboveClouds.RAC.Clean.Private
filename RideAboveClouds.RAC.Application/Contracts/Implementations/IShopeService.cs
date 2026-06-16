using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IShopeService
    {
        Task<Guid> AddShopeAsync(CreateShopeDto shopeDto);
        Task DeleteShopeAsync(int shopeId);
        Task UpdateShopeAsync(UpdateShopeDto shopeDto);
        Task<List<ShopeDto>> GetAllShopesAsync();
        Task<ShopeDto> GetShopeByIdAsync(int shopeId);
        Task<bool> ShopeIsExistsAsync(Guid code);
        Task<ShopeDto> GetShopeByCodeAsync(Guid code);
        Task<List<ShopeDto>> GetAllShopesByGovernorateAsync(int governorateId);
    }
}
