using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.SubscriptionTripValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class SubscriptionTripService : ISubscriptionTripService
    {
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IMapper _mapper;

        public SubscriptionTripService(ISubscriptionTripRepository subscriptionTripRepository,
            ITripRepository tripRepository, IMapper mapper)
        {
            _subscriptionTripRepository = subscriptionTripRepository;
            _tripRepository = tripRepository;
            _mapper = mapper;
        }

        public async Task<int> AddSubscriptionTripAsync(CreateSubscriptionTripDto subscriptionTripDto)
        {
            var subscriptionValidator = new CreateSubscriptionDtoValidator(_subscriptionTripRepository, _tripRepository);
            var validationResult = await subscriptionValidator.ValidateAsync(subscriptionTripDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var subsDomain = _mapper.Map<SubscriptionTrip>(subscriptionTripDto);

            subsDomain.Status = false;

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

            return subsDto;
        }

        public async Task<SubscriptionTripDto> GetSubscriptionTripByIdAsync(int subscriptionId)
        {
            var sub = await _subscriptionTripRepository.GetByIdAsync(subscriptionId);

            if (sub is null)
                throw new NotFoundException("This Subscription Not found.", subscriptionId);

            var subDto = _mapper.Map<SubscriptionTripDto>(sub);

            return subDto;
        }
    }
}
