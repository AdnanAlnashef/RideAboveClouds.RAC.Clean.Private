using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.SubscriptionTripValidation;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class SubscriptionTripService : ISubscriptionTripService
    {
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IRiderPackageRepository _riderPackageRepository;

        public SubscriptionTripService(ISubscriptionTripRepository subscriptionTripRepository,
            ITripRepository tripRepository, IMapper mapper, IUserServiceIdentity userServiceIdentity,
            IRiderPackageRepository riderPackageRepository)
        {
            _subscriptionTripRepository = subscriptionTripRepository;
            _tripRepository = tripRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
            _riderPackageRepository = riderPackageRepository;
        }

        public async Task<int> AddSubscriptionTripAsync(CreateSubscriptionTripDto subscriptionTripDto)
        {
            var subscriptionValidator = new CreateSubscriptionDtoValidator(_subscriptionTripRepository, _tripRepository);
            var validationResult = await subscriptionValidator.ValidateAsync(subscriptionTripDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var subsDomain = _mapper.Map<SubscriptionTrip>(subscriptionTripDto);

            var trip = await _tripRepository.GetTripWithDetailsByIdAsync(subsDomain.TripId);

            if (trip is null)
                throw new NotFoundException("This trip was not found.", subsDomain.TripId);

            subsDomain.Status = trip.TripType == TripType.Free ? true : false;

            int id = await _subscriptionTripRepository.CreateAsync(subsDomain);

            return id;
        }

        public async Task<int> AddSubscriptionTripByPackagePlanAsync(CreateSubscriptionTripDto subscriptionTripDto)
        {
            var subscriptionValidator = new CreateSubscriptionDtoValidator(_subscriptionTripRepository, _tripRepository);
            var validationResult = await subscriptionValidator.ValidateAsync(subscriptionTripDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var plan = await _riderPackageRepository.GetRiderPackageByRiderIdAsync(subscriptionTripDto.SubscriberId);

            if (plan is null)
                throw new BadRequestException("This Rider was not have a plan.");

            if (plan.DurationInDays <= 0 || plan.TripNumber <= 0)
                throw new BadRequestException("The your plan has expired.");

            plan.TripNumber -= 1;
            await _riderPackageRepository.UpdateAsync(plan);

            var subsDomain = _mapper.Map<SubscriptionTrip>(subscriptionTripDto);

            int id = await _subscriptionTripRepository.CreateAsync(subsDomain);

            return id;
        }

        public async Task DeleteSubscriptionTripAsync(int subscriptionId)
        {
            var sub = await _subscriptionTripRepository.GetByIdAsync(subscriptionId);

            if (sub is null)
                throw new NotFoundException("This Subscription Not found.", subscriptionId);

            if (sub.Status == true)
                throw new BadRequestException("You can't Remove this subscription.");

            await _subscriptionTripRepository.DeleteAsync(sub);
        }

        public async Task<List<SubscriptionTripDto>> GetAllSubscriptionTripsAsync()
        {
            var subs = await _subscriptionTripRepository.GetAllSubscriptionTripsWithDetailesAsync();

            var subsDto = _mapper.Map<List<SubscriptionTripDto>>(subs);

            foreach (var sub in subsDto)
                sub.Subscriber = await _userServiceIdentity.GetUserByIdAsync(sub.Subscriber.ApplicationUserId);

            return subsDto;
        }

        public async Task<List<SubscriptionTripDto>> GetAllSubscriptionTripsByUserIdAsync(int userId)
        {
            var subs = await _subscriptionTripRepository.GetAllSubsciptionTripsByUserIdAsync(userId);

            var subsDto = _mapper.Map<List<SubscriptionTripDto>>(subs);

            foreach (var sub in subsDto)
                sub.Subscriber = await _userServiceIdentity.GetUserByIdAsync(sub.Subscriber.ApplicationUserId);

            return subsDto;
        }

        public async Task<SubscriptionTripDto> GetSubscriptionTripByIdAsync(int subscriptionId)
        {
            var sub = await _subscriptionTripRepository.GetSubscriptionTripByIdAsync(subscriptionId);

            if (sub is null)
                throw new NotFoundException("This Subscription Not found.", subscriptionId);

            var subDto = _mapper.Map<SubscriptionTripDto>(sub);

            subDto.Subscriber = await _userServiceIdentity.GetUserByIdAsync(subDto.Subscriber.ApplicationUserId);

            return subDto;
        }
    }
}
