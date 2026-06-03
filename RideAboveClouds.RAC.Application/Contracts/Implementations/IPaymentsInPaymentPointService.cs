using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IPaymentsInPaymentPointService
    {
        Task<List<ShopePackageDto>> GetAllSubscribersWithShopePackagePlanAsync();
        Task<List<SubscriptionTripDto>> GetAllSubscribersWithTripAsync();
        Task<List<RiderPackageDto>> GetAllSubscribersWithRiderPackagePlanAsync();
        Task PaymentForShopePackageAsync(int paymentPointId, int shopeId, Guid codeConfirmation);
        Task PaymentForRdierPackageAsync(int paymentPointId, int riderId, Guid codeConfirmation);
        Task PaymentForSubscriberTripAsync(int paymentPointId, int riderId, Guid codeConfirmation);
    }
}
