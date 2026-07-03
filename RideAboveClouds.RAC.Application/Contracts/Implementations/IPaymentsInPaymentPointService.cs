using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IPaymentsInPaymentPointService
    {
        Task<List<ShopePackageDto>> GetAllSubscribersWithShopePackagePlanAsync();
        Task<List<SubscriptionTripDto>> GetAllSubscribersWithTripAsync();
        Task<List<RiderPackageDto>> GetAllSubscribersWithRiderPackagePlanAsync();
        Task<List<SponsorshipRequestDto>> GetAllSponsorshipRequestsAsync();
        Task PaymentForShopePackageAsync(CreatePaymentsInPaymentPointDto createPayments);
        Task PaymentForRdierPackageAsync(CreatePaymentsInPaymentPointDto createPayments);
        Task PaymentForSubscriberTripAsync(CreatePaymentsInPaymentPointDto createPayments);
        Task PaymentForSponsorshipRequestAsync(CreatePaymentsInPaymentPointDto createPayments);
    }
}
