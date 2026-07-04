using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.PaymentsInPaymentPointValidation;
using RideAboveClouds.RAC.Domain;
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
        private readonly ISponsorshipRequestRepository _sponsorshipRequestRepository;
        private readonly ISponsoringCompanyRepository _sponsoringCompanyRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IProccesPaymentRepository _proccesPaymentRepository;
        private readonly INotificationService _notificationService;

        public PaymentsInPaymentPointService(IMapper mapper, ISubscriptionTripRepository subscriptionTripRepository, 
            IRiderPackageRepository riderPackageRepository, IShopePackageRepository shopePackageRepository,
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository, 
            IPaymentPointRepository paymentPointRepository, IProccesPaymentService proccesPaymentService,
            IShopeRepository shopeRepository, ISponsorshipRequestRepository sponsorshipRequestRepository,
            ISponsoringCompanyRepository sponsoringCompanyRepository, ITripRepository tripRepository,
            IProccesPaymentRepository proccesPaymentRepository, INotificationService notificationService)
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
            _sponsorshipRequestRepository = sponsorshipRequestRepository;
            _sponsoringCompanyRepository = sponsoringCompanyRepository;
            _tripRepository = tripRepository;
            _proccesPaymentRepository = proccesPaymentRepository;
            _notificationService = notificationService;
        }

        public async Task ProcessPaymentAsync(int userId, int paymentPointId, double paidValue, 
            PaymentType paymentType, PaymentMethod paymentMethod, Guid code, int refrencesId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("User not found.", userId);

            var paymentPoint = await _paymentPointRepository.GetByIdAsync(paymentPointId);

            if (paymentPoint is null)
                throw new NotFoundException("Payment point not found.", paymentPointId);

            var payment = new ProccesPayment
            {
                UserId = userId,
                PaymentPointId = paymentPointId,
                PaidValue = paidValue,
                PaymentType = paymentType,
                PaymentMethod = paymentMethod,
                Status = true,
                RefrencesId = refrencesId,
                CashPointConfirmationCode = code
            };

            await _proccesPaymentRepository.CreateAsync(payment);

            var notificationText = $"A payment of {paidValue} was received successfully on {DateTime.Now:dd/MM/yyyy HH:mm}.";

            await _notificationService.AddNotificationAsync(new CreateNotificationDto
            {
                Text = notificationText,
                NotificationType = NotificationType.PaymentSuccess,
                UserId = userId
            });
        }

        public async Task<List<SponsorshipRequestDto>> GetAllSponsorshipRequestsAsync()
        {
            var sponsorshipRequests = await _sponsorshipRequestRepository.GetAllSponsorshipRequestsWithDetailsAsync();
            sponsorshipRequests = sponsorshipRequests.Where(x => x.Status == true && x.PaymentStatus == false).ToList();

            var sponsorshipRequestsDto = _mapper.Map<List<SponsorshipRequestDto>>(sponsorshipRequests);

            foreach(var sp in sponsorshipRequestsDto)
            {
                var orgId = sp.Trip.User.Id;
                var orgExp = sp.Trip.User.ExperianceYears;
                var adminId = sp.Admin.Id;
                var adminExp = sp.Admin.ExperianceYears;
                sp.Admin = await _userServiceIdentity.GetUserByIdAsync(sp.Admin.ApplicationUserId);
                sp.Trip.User = await _userServiceIdentity.GetUserByIdAsync(sp.Trip.User.ApplicationUserId);
                sp.Admin.Id = adminId;
                sp.Admin.ExperianceYears = adminExp;
                sp.Trip.User.Id = orgId;
                sp.Trip.User.ExperianceYears = orgExp;
            }

            return sponsorshipRequestsDto;
        }

        public async Task<List<RiderPackageDto>> GetAllSubscribersWithRiderPackagePlanAsync()
        {
            var riderPackages = await _riderPackageRepository.GetAllRiderPackagesWithDetailsAsync();

            riderPackages = riderPackages.Where(x => x.Status == false).ToList();

            var riderPackagesDto = _mapper.Map<List<RiderPackageDto>>(riderPackages);

            foreach (var pkg in riderPackagesDto)
            {
                var id = pkg.Rider.Id;
                var exp = pkg.Rider.ExperianceYears;
                pkg.Rider = await _userServiceIdentity.GetUserByIdAsync(pkg.Rider.ApplicationUserId);
                pkg.Rider.Id = id;
                pkg.Rider.ExperianceYears = exp;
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
                var id = sub.Subscriber.Id;
                var exp = sub.Subscriber.ExperianceYears;
                sub.Subscriber = await _userServiceIdentity.GetUserByIdAsync(sub.Subscriber.ApplicationUserId);
                sub.Subscriber.Id = id;
                sub.Subscriber.ExperianceYears = exp;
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

            await ProcessPaymentAsync(createPayments.UserId, createPayments.PaymentPointId, riderPakcage.RiderPackagePlan.Price,
                PaymentType.ForRiderPackage, PaymentMethod.Cash, createPayments.ConfirmationCode, riderPakcage.Id);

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

            await ProcessPaymentAsync(createPayments.UserId, createPayments.PaymentPointId, shopePackage.ShopePachagePlan.Price,
                PaymentType.ForShopePackage, PaymentMethod.Cash, createPayments.ConfirmationCode, shopePackage.Id);

            shopePackage.Status = true;
            shopePackage.CreatedDate = DateTime.Now;
            paymentPoint.WalletBalance += shopePackage.ShopePachagePlan.Price;
            paymentPoint.TotalCommissionEarned += shopePackage.ShopePachagePlan.Price * paymentPoint.CommissionRate;

            await _shopePackageRepository.UpdateAsync(shopePackage);
            await _paymentPointRepository.UpdateAsync(paymentPoint);
        }

        public async Task PaymentForSponsorshipRequestAsync(CreatePaymentsInPaymentPointDto createPayments)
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
                throw new NotFoundException("This user was not found.", createPayments.UserId);

            var sponsorshipRequest = await _sponsorshipRequestRepository.GetSponsorshipRequestByConfirmationCodeAsync(
                createPayments.UserId, createPayments.ConfirmationCode);

            if (sponsorshipRequest is null)
                throw new NotFoundException("This sponsorshipRequest was not found.", createPayments.ConfirmationCode);

            var trip = await _tripRepository.GetByIdAsync(sponsorshipRequest.TripId);

            if (trip is null)
                throw new NotFoundException("This trip was not found.", sponsorshipRequest.TripId);

            await ProcessPaymentAsync(createPayments.UserId, createPayments.PaymentPointId, sponsorshipRequest.Cost,
                PaymentType.ForSponsorshipTrip, PaymentMethod.Cash, createPayments.ConfirmationCode, sponsorshipRequest.Id);

            paymentPoint.WalletBalance += sponsorshipRequest.Cost;
            paymentPoint.TotalCommissionEarned += sponsorshipRequest.Cost * paymentPoint.CommissionRate;
            sponsorshipRequest.PaymentStatus = true;
            trip.Status = true;

            await _paymentPointRepository.UpdateAsync(paymentPoint);
            await _sponsorshipRequestRepository.UpdateAsync(sponsorshipRequest);
            await _tripRepository.UpdateAsync(trip);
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

            await ProcessPaymentAsync(createPayments.UserId, createPayments.PaymentPointId, subscriptionTrip.Trip.Cost,
                PaymentType.ForSubscription, PaymentMethod.Cash, createPayments.ConfirmationCode, subscriptionTrip.Id);

            subscriptionTrip.Status = true;
            paymentPoint.WalletBalance += subscriptionTrip.Trip.Cost;
            paymentPoint.TotalCommissionEarned += subscriptionTrip.Trip.Cost * paymentPoint.CommissionRate;

            await _subscriptionTripRepository.UpdateAsync(subscriptionTrip);
            await _paymentPointRepository.UpdateAsync(paymentPoint);
        }
    }
}
