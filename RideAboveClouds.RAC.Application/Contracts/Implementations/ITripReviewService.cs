using RideAboveClouds.RAC.Application.DTOs.TripReviewDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITripReviewService
    {
        Task<int> AddTripReviewAsync(CreateTripReviewDto tripReviewDto);
        Task UpdateTripReviewAsync(UpdateTripReviewDto tripReviewDto);
        Task DeleteTripReviewAsync(int id);
        Task<List<TripReviewDto>> GetAllTripReviewsAsync();
        Task<TripReviewDto> GetTripReviewByIdAsync(int id);
    }
}
