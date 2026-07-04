using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Domain.Enums;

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
        Task ProcessPaymentAsync(int userId, int paymentPointId, double paidValue,
           PaymentType paymentType, PaymentMethod paymentMethod, Guid code, int refrencesId);
    }
}
