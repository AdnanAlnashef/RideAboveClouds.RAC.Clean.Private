using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IPenaltyService
    {
        Task<List<PenaltyDto>> GetAllPenaltiesAsync();
        Task<PenaltyDto> GetPenaltyByIdAsync(int penaltyId);
        Task<int> AddPenaltyAsync(CreatePenaltyDto createPenaltyDto);
        Task UpdatePenaltyAsync(UpdatePenaltyDto updatePenaltyDto);
        Task DeletePenaltyAsync(int penaltyId);
    }
}
