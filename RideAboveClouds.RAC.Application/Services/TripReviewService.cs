using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.TripReviewDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.TripReviewValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class TripReviewService : ITripReviewService
    {
        private readonly ITripReviewRepository _tripReviewRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IMapper _mapper;

        public TripReviewService(ITripReviewRepository tripReviewRepository,
            IUserRepository userRepository,
            ITripRepository tripRepository,
            IMapper mapper)
        {
            _tripReviewRepository = tripReviewRepository;
            _userRepository = userRepository;
            _tripRepository = tripRepository;
            _mapper = mapper;
        }

        public async Task<int> AddTripReviewAsync(CreateTripReviewDto tripReviewDto)
        {
            var validator = new CreateTripReviewDtoValidator();
            var validationResult = await validator.ValidateAsync(tripReviewDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var subscriber = await _userRepository.GetByIdAsync(tripReviewDto.SubscriberId);
            if (subscriber is null)
                throw new NotFoundException("Subscriber not found.", tripReviewDto.SubscriberId);

            var trip = await _tripRepository.GetByIdAsync(tripReviewDto.TripId);
            if (trip is null)
                throw new NotFoundException("Trip not found.", tripReviewDto.TripId);

            var tripReview = _mapper.Map<TripReview>(tripReviewDto);
            return await _tripReviewRepository.CreateAsync(tripReview);
        }

        public async Task UpdateTripReviewAsync(UpdateTripReviewDto tripReviewDto)
        {
            var validator = new UpdateTripReviewDtoValidator();
            var validationResult = await validator.ValidateAsync(tripReviewDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var existing = await _tripReviewRepository.GetByIdAsync(tripReviewDto.Id);
            if (existing is null)
                throw new NotFoundException("Trip review not found.", tripReviewDto.Id);

            var subscriber = await _userRepository.GetByIdAsync(tripReviewDto.SubscriberId);
            if (subscriber is null)
                throw new NotFoundException("Subscriber not found.", tripReviewDto.SubscriberId);

            var trip = await _tripRepository.GetByIdAsync(tripReviewDto.TripId);
            if (trip is null)
                throw new NotFoundException("Trip not found.", tripReviewDto.TripId);

            _mapper.Map(tripReviewDto, existing);
            await _tripReviewRepository.UpdateAsync(existing);
        }

        public async Task DeleteTripReviewAsync(int id)
        {
            var existing = await _tripReviewRepository.GetByIdAsync(id);
            if (existing is null)
                throw new NotFoundException("Trip review not found.", id);

            await _tripReviewRepository.DeleteAsync(existing);
        }

        public async Task<List<TripReviewDto>> GetAllTripReviewsAsync()
        {
            var reviews = await _tripReviewRepository.GetAllTripReviewsWithDetailsAsync();
            return _mapper.Map<List<TripReviewDto>>(reviews);
        }

        public async Task<TripReviewDto> GetTripReviewByIdAsync(int id)
        {
            var review = await _tripReviewRepository.GetTripReviewWithDetailsByIdAsync(id);
            if (review is null)
                throw new NotFoundException("Trip review not found.", id);

            return _mapper.Map<TripReviewDto>(review);
        }
    }
}
