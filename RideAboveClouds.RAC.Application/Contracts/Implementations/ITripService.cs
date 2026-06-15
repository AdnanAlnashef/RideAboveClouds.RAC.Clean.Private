using RideAboveClouds.RAC.Application.DTOs.TripDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITripService
    {
        Task<int> AddTripAsync(CreateTripDto dto);
        Task UpdateTripAsync(UpdateTripDto dto);
        Task DeleteTripAsync(int id);
        Task<List<TripDto>> GetAllTripsAsync();
        Task<TripDto> GetTripByIdAsync(int id);
        Task ChangeStatusTripAsync(int id, bool status);
        Task<List<TripDto>> GetAllFreeAcceptedTripsAsync();
        Task<List<TripDto>> GetAllPaidAcceptedTripsAsync();
    }
}
