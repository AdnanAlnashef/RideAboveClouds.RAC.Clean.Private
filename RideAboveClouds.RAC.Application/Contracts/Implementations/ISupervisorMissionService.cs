using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ISupervisorMissionService
    {
        Task<List<SupervisorMissionDto>> GetAllSupervisorMissionsAsync();
        Task<SupervisorMissionDto> GetSupervisorMissionByIdAsync(int supervisorMissionId);
        Task<int> AddSupervisorMissionAsync(CreateSupervisorMissionDto supervisorMissionDto);
        Task UpdateSupervisorMissionAsync(UpdateSuperMissionDto superMissionDto);
        Task DeleteSupervisorMissionAsync(int supervisorMissionId);
        Task ChangeStatusForSupervisorMissionAsync(int missionId, bool status);
    }
}
