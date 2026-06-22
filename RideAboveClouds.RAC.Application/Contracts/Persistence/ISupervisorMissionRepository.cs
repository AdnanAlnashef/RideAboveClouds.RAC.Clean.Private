using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ISupervisorMissionRepository : IGenericRepository<SupervisorMission>
    {
        Task<List<SupervisorMission>> GetAllSupervisorMissionsWithDetailsAsync();
        Task<SupervisorMission> GetSupervisorMissionByIdWithDetailsAsync(int supervisorMissionId);
    }
}
