using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITripService
    {
        Task<int> AddTripAsync(CreateTripDto dto, SponsorshipLevel? sponsorshipLevel = null);
        Task UpdateTripAsync(UpdateTripDto dto);
        Task DeleteTripAsync(int id);
        Task<List<TripDto>> GetAllTripsAsync();
        Task<TripDto> GetTripByIdAsync(int id);
        Task ChangeStatusTripAsync(int id, bool status);
        Task<List<TripDto>> GetAllFreeAcceptedTripsAsync(int? governorateId = null);
        Task<List<TripDto>> GetAllPaidAcceptedTripsAsync(int? governorateId = null);
        Task<List<TripDto>> GetCompletedTripsByRiderIdAsync(int riderId);
    }
}
