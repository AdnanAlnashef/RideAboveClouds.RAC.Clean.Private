using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.TripRequestValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class TripRequestService : ITripRequestService
    {
        private readonly ITripRequestRepository _tripRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IMapper _mapper;

        public TripRequestService(ITripRequestRepository tripRequestRepository,
            IUserRepository userRepository, ITripRepository tripRepository, IMapper mapper)
        {
            _tripRequestRepository = tripRequestRepository;
            _userRepository = userRepository;
            _tripRepository = tripRepository;
            _mapper = mapper;
        }

        public async Task<int> AddTripRequestAsync(CreateTripRequestDto tripRequestDto)
        {
            var validator = new CreateTripRequestDtoValidator();
            var validationResult = await validator.ValidateAsync(tripRequestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var admin = await _userRepository.GetByIdAsync(tripRequestDto.AdminId);

            if (admin is null)
                throw new NotFoundException("Admin user not found.", tripRequestDto.AdminId);

            var trip = await _tripRepository.GetByIdAsync(tripRequestDto.TripId);

            if (trip is null)
                throw new NotFoundException("Trip not found.", tripRequestDto.TripId);

            var tripRequest = _mapper.Map<TripRequest>(tripRequestDto);

            tripRequest.Status = false;

            return await _tripRequestRepository.CreateAsync(tripRequest);
        }

        public async Task UpdateTripRequestAsync(UpdateTripRequestDto tripRequestDto)
        {
            var validator = new UpdateTripRequestDtoValidator();
            var validationResult = await validator.ValidateAsync(tripRequestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var existing = await _tripRequestRepository.GetByIdAsync(tripRequestDto.Id);

            if (existing is null)
                throw new NotFoundException("Trip request not found.", tripRequestDto.Id);

            var admin = await _userRepository.GetByIdAsync(tripRequestDto.AdminId);

            if (admin is null)
                throw new NotFoundException("Admin user not found.", tripRequestDto.AdminId);

            var trip = await _tripRepository.GetByIdAsync(tripRequestDto.TripId);

            if (trip is null)
                throw new NotFoundException("Trip not found.", tripRequestDto.TripId);

            if (tripRequestDto.Status == true)
                await _tripRepository.ChangeStatusForTripAsync(tripRequestDto.TripId, true);

            _mapper.Map(tripRequestDto, existing);

            await _tripRequestRepository.UpdateAsync(existing);
        }

        public async Task DeleteTripRequestAsync(int id)
        {
            var existing = await _tripRequestRepository.GetByIdAsync(id);

            if (existing is null)
                throw new NotFoundException("Trip request not found.", id);

            await _tripRequestRepository.DeleteAsync(existing);
        }

        public async Task<List<TripRequestDto>> GetAllTripRequestsAsync()
        {
            var requests = await _tripRequestRepository.GetAllTripRequestsWithDetailsAsync();

            return _mapper.Map<List<TripRequestDto>>(requests);
        }

        public async Task<TripRequestDto> GetTripRequestByIdAsync(int id)
        {
            var request = await _tripRequestRepository.GetTripRequestWithDetailsByIdAsync(id);

            if (request is null)
                throw new NotFoundException("Trip request not found.", id);

            return _mapper.Map<TripRequestDto>(request);
        }

        public async Task ChangeStatusForTripRequestAsync(int tripRequestId, bool status)
        {
            var request = await _tripRequestRepository.GetByIdAsync(tripRequestId);

            if (request is null)
                throw new NotFoundException("This request not found.", tripRequestId);

            request.Status = status;

            if (status == true)
                await _tripRepository.ChangeStatusForTripAsync(request.TripId, true);

            await _tripRequestRepository.UpdateAsync(request);
        }
    }
}
