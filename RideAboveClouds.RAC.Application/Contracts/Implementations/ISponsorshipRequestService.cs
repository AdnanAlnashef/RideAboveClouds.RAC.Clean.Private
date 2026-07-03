using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ISponsorshipRequestService
    {
        Task<int> AddSponsorshipRequestAsync(CreateSponsorshipRequestDto sponsorshipRequestDto);
        Task UpdateSponsorshipRequestAsync(UpdateSponsorshipRequestDto sponsorshipRequestDto);
        Task DeleteSponsorshipRequestAsync(int id);
        Task<List<SponsorshipRequestDto>> GetAllSponsorshipRequestsAsync();
        Task<SponsorshipRequestDto> GetSponsorshipRequestByIdAsync(int id);
        Task ChangeStatusForSponsorshipRequestAsync(int id, bool status);
        Task ChangePaymentStatusForSponsorshipRequestAsync(int id, bool paymentStatus);
    }
}
