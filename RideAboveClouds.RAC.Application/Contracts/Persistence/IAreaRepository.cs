using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IAreaRepository : IGenericRepository<Area>
    {
        Task<List<Area>> GetAllAreasWithGovernorateDto();
        Task<Area> GetAreaWithGovernorateDto(int id);
    }
}
