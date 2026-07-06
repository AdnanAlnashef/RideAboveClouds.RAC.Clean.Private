using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IBanRiderRequestService
    {
        Task<List<BanRiderRequestDto>> GetAllBanRequestsAsync();
        Task<BanRiderRequestDto> GetBanRequestByIdAsync(int id);
        Task<int> CreateBanRequestAsync(CreateBanRiderRequestDto requestDto);
        Task UpdateBanRequestAsync(UpdateBanRiderRequestDto requestDto);
        Task DeleteBanRequestAsync(int id);
    }
}
