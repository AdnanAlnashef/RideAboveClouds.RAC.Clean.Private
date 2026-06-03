using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Application.Exceptions;

namespace RideAboveClouds.RAC.Application.Services
{
    public class PaymentsInPaymentPointService : IPaymentsInPaymentPointService
    {
        private readonly IMapper _mapper;
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly IRiderPackageRepository _riderPackageRepository;
        private readonly IShopePackageRepository _shopePackageRepository;
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public PaymentsInPaymentPointService(IMapper mapper, ISubscriptionTripRepository subscriptionTripRepository, 
            IRiderPackageRepository riderPackageRepository, IShopePackageRepository shopePackageRepository,
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository, IPaymentPointRepository paymentPointRepository)
        {
            _mapper = mapper;
            _subscriptionTripRepository = subscriptionTripRepository;
            _riderPackageRepository = riderPackageRepository;
            _shopePackageRepository = shopePackageRepository;
            _userServiceIdentity = userServiceIdentity;
            _userRepository = userRepository;
            _paymentPointRepository = paymentPointRepository;
        }

        public async Task<List<RiderPackageDto>> GetAllSubscribersWithRiderPackagePlanAsync()
        {
            var riderPackages = await _riderPackageRepository.GetAllRiderPackagesWithDetailsAsync();

            var reiderPackagesDto = _mapper.Map<List<RiderPackageDto>>(riderPackages);

            return reiderPackagesDto;
        }

        public async Task<List<ShopePackageDto>> GetAllSubscribersWithShopePackagePlanAsync()
        {
            var shopePackages = await _shopePackageRepository.GetAllShopePackagesWithDetailsAsync();

            var shopePackagesDto = _mapper.Map<List<ShopePackageDto>>(shopePackages);

            return shopePackagesDto;
        }

        public async Task<List<SubscriptionTripDto>> GetAllSubscribersWithTripAsync()
        {
            var subscriptionTrips = await _subscriptionTripRepository.GetAllSubscriptionTripsWithDetailesAsync();

            var subscriptionTripsDto = _mapper.Map<List<SubscriptionTripDto>>(subscriptionTrips);

            return subscriptionTripsDto;
        }

        public async Task PaymentForRdierPackageAsync(int paymentPointId, int riderId, Guid codeConfirmation)
        {
            var paymentPoint = await _paymentPointRepository.GetByIdAsync(paymentPointId);

            if (paymentPoint is null)
                throw new NotFoundException("Payment point not found.", paymentPointId);

            var rider = await _userRepository.GetByIdAsync(riderId);

            if (rider is null)
                throw new NotFoundException("Rider Not Found.", riderId);

            var riderPakcage = await _riderPackageRepository.GetRiderPackageByConfirmationCodeAsync(codeConfirmation);

            if (riderPakcage is null)
                throw new NotFoundException("This Rider Package Plan Not Found.", codeConfirmation);


        }

        public async Task PaymentForShopePackageAsync(int paymentPointId, int shopeId, Guid codeConfirmation)
        {

        }

        public async Task PaymentForSubscriberTripAsync(int paymentPointId, int riderId, Guid codeConfirmation)
        {

        }
    }
}
