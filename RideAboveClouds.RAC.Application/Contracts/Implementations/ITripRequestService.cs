using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITripRequestService
    {
        Task<int> AddTripRequestAsync(CreateTripRequestDto tripRequestDto);
        Task UpdateTripRequestAsync(UpdateTripRequestDto tripRequestDto);
        Task DeleteTripRequestAsync(int id);
        Task<List<TripRequestDto>> GetAllTripRequestsAsync();
        Task<TripRequestDto> GetTripRequestByIdAsync(int id);
        Task ChangeStatusForTripRequestAsync(int tripRequestId, bool status);
    }
}
