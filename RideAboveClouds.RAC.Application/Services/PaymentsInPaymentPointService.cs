using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.PaymentsInPaymentPointValidation;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class PaymentsInPaymentPointService : IPaymentsInPaymentPointService
    {
        private readonly IMapper _mapper;
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly IRiderPackageRepository _riderPackageRepository;
        private readonly IShopePackageRepository _shopePackageRepository;
        private readonly IShopeRepository _shopeRepository;
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IProccesPaymentService _proccesPaymentService;
        private readonly IUserRepository _userRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public PaymentsInPaymentPointService(IMapper mapper, ISubscriptionTripRepository subscriptionTripRepository, 
            IRiderPackageRepository riderPackageRepository, IShopePackageRepository shopePackageRepository,
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository, 
            IPaymentPointRepository paymentPointRepository, IProccesPaymentService proccesPaymentService,
            IShopeRepository shopeRepository)
        {
            _mapper = mapper;
            _subscriptionTripRepository = subscriptionTripRepository;
            _riderPackageRepository = riderPackageRepository;
            _shopePackageRepository = shopePackageRepository;
            _userServiceIdentity = userServiceIdentity;
            _userRepository = userRepository;
            _paymentPointRepository = paymentPointRepository;
            _proccesPaymentService = proccesPaymentService;
            _shopeRepository = shopeRepository;
        }

        public async Task<List<RiderPackageDto>> GetAllSubscribersWithRiderPackagePlanAsync()
        {
            var riderPackages = await _riderPackageRepository.GetAllRiderPackagesWithDetailsAsync();

            riderPackages = riderPackages.Where(x => x.Status == false).ToList();

            var riderPackagesDto = _mapper.Map<List<RiderPackageDto>>(riderPackages);

            foreach (var pkg in riderPackagesDto)
            {
                pkg.Rider = await _userServiceIdentity.GetUserByIdAsync(pkg.Rider.ApplicationUserId);
            }

            return riderPackagesDto;
        }

        public async Task<List<ShopePackageDto>> GetAllSubscribersWithShopePackagePlanAsync()
        {
            var shopePackages = await _shopePackageRepository.GetAllShopePackagesWithDetailsAsync();

            shopePackages = shopePackages.Where(x => x.Status == false).ToList();

            var shopePackagesDto = _mapper.Map<List<ShopePackageDto>>(shopePackages);

            return shopePackagesDto;
        }

        public async Task<List<SubscriptionTripDto>> GetAllSubscribersWithTripAsync()
        {
            var subscriptionTrips = await _subscriptionTripRepository.GetAllSubscriptionTripsWithDetailesAsync();

            subscriptionTrips = subscriptionTrips.Where(x => x.Status == false).ToList();

            var subscriptionTripsDto = _mapper.Map<List<SubscriptionTripDto>>(subscriptionTrips);

            foreach (var sub in subscriptionTripsDto)
            {
                sub.Subscriber = await _userServiceIdentity.GetUserByIdAsync(sub.Subscriber.ApplicationUserId);
            }

            return subscriptionTripsDto;
        }

        public async Task PaymentForRdierPackageAsync(CreatePaymentsInPaymentPointDto createPayments)
        {
            var paymentValidator = new CreatePaymentsInpaymentPointDtoValidator();
            var validationResult = await paymentValidator.ValidateAsync(createPayments);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var paymentPoint = await _paymentPointRepository.GetByIdAsync(createPayments.PaymentPointId);

            if (paymentPoint is null)
                throw new NotFoundException("Payment point not found.", createPayments.PaymentPointId);

            var rider = await _userRepository.GetByIdAsync(createPayments.UserId);

            if (rider is null)
                throw new NotFoundException("Rider Not Found.", createPayments.UserId);

            var riderPakcage = await _riderPackageRepository
                .GetRiderPackageByConfirmationCodeAsync(createPayments.UserId, createPayments.ConfirmationCode);

            if (riderPakcage is null)
                throw new NotFoundException("This Rider Package Plan Not Found.", createPayments.ConfirmationCode);

            var proccesPayment = new CreateProccesPaymentDto
            {
                PaidValue = riderPakcage.RiderPackagePlan.Price,
                UserId = rider.Id,
                CashPointConfirmationCode = createPayments.ConfirmationCode,
                PaymentPointId = paymentPoint.Id,
                PaymentMethod = PaymentMethod.Cash,
                PaymentType = PaymentType.ForRiderPackage,
                RefrencesId = riderPakcage.Id
            };

            await _proccesPaymentService.AddProccesPaymentAsync(proccesPayment);

            riderPakcage.Status = true;
            riderPakcage.CreatedDate = DateTime.Now;
            paymentPoint.WalletBalance += riderPakcage.RiderPackagePlan.Price;
            paymentPoint.TotalCommissionEarned += riderPakcage.RiderPackagePlan.Price * paymentPoint.CommissionRate;

            await _riderPackageRepository.UpdateAsync(riderPakcage);
            await _paymentPointRepository.UpdateAsync(paymentPoint);
        }

        public async Task PaymentForShopePackageAsync(CreatePaymentsInPaymentPointDto createPayments)
        {
            var paymentValidator = new CreatePaymentsInpaymentPointDtoValidator();
            var validationResult = await paymentValidator.ValidateAsync(createPayments);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var shope = await _shopeRepository.GetByIdAsync(createPayments.UserId);

            if (shope is null)
                throw new NotFoundException("Shope Not Found.", createPayments.UserId);

            var paymentPoint = await _paymentPointRepository.GetByIdAsync(createPayments.PaymentPointId);

            if (paymentPoint is null)
                throw new NotFoundException("Payment point not found.", createPayments.PaymentPointId);

            var shopePackage = await _shopePackageRepository
                .GetShopePackageByConfirmationCodeAsync(createPayments.UserId, createPayments.ConfirmationCode);

            if (shopePackage is null)
                throw new NotFoundException("This Shope Package Plan Not Found.", createPayments.ConfirmationCode);

            var proccesPayment = new CreateProccesPaymentDto
            {
                PaidValue = shopePackage.ShopePachagePlan.Price,
                ShopeId = shope.Id,
                CashPointConfirmationCode = createPayments.ConfirmationCode,
                PaymentPointId = paymentPoint.Id,
                PaymentMethod = PaymentMethod.Cash,
                PaymentType = PaymentType.ForShopePackage,
                RefrencesId = shopePackage.Id
            };

            await _proccesPaymentService.AddProccesPaymentAsync(proccesPayment);

            shopePackage.Status = true;
            shopePackage.CreatedDate = DateTime.Now;
            paymentPoint.WalletBalance += shopePackage.ShopePachagePlan.Price;
            paymentPoint.TotalCommissionEarned += shopePackage.ShopePachagePlan.Price * paymentPoint.CommissionRate;

            await _shopePackageRepository.UpdateAsync(shopePackage);
            await _paymentPointRepository.UpdateAsync(paymentPoint);
        }

        public async Task PaymentForSubscriberTripAsync(CreatePaymentsInPaymentPointDto createPayments)
        {
            var paymentValidator = new CreatePaymentsInpaymentPointDtoValidator();
            var validationResult = await paymentValidator.ValidateAsync(createPayments);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var paymentPoint = await _paymentPointRepository.GetByIdAsync(createPayments.PaymentPointId);

            if (paymentPoint is null)
                throw new NotFoundException("Payment point not found.", createPayments.PaymentPointId);

            var user = await _userRepository.GetByIdAsync(createPayments.UserId);

            if (user is null)
                throw new NotFoundException("User Not Found.", createPayments.UserId);

            var subscriptionTrip = await _subscriptionTripRepository
                .GetSubscriptionTripByConfirmationCodeAsync(createPayments.UserId, createPayments.ConfirmationCode);

            if (subscriptionTrip is null)
                throw new NotFoundException("This Subscription Trip Not Found.", createPayments.ConfirmationCode);

            var proccesPayment = new CreateProccesPaymentDto
            {
                PaidValue = subscriptionTrip.Trip.Cost,
                UserId = user.Id,
                CashPointConfirmationCode = createPayments.ConfirmationCode,
                PaymentPointId = paymentPoint.Id,
                PaymentMethod = PaymentMethod.Cash,
                PaymentType = PaymentType.ForSubscription,
                RefrencesId = subscriptionTrip.Id
            };

            await _proccesPaymentService.AddProccesPaymentAsync(proccesPayment);

            subscriptionTrip.Status = true;
            paymentPoint.WalletBalance += subscriptionTrip.Trip.Cost;
            paymentPoint.TotalCommissionEarned += subscriptionTrip.Trip.Cost * paymentPoint.CommissionRate;

            await _subscriptionTripRepository.UpdateAsync(subscriptionTrip);
            await _paymentPointRepository.UpdateAsync(paymentPoint);
        }
    }
}
