using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IAreaService
    {
        Task<List<AreaDto>> GetAllAreasAsync();
        Task<int> AddAreaAsync(CreateAreaDto area);
        Task UpdateAreaAsync(AreaDto area);
        Task DeleteAreaAsync(int id);
        Task<AreaDto> GetAreaByIdAsync(int id);
    }
}
