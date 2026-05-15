using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.TripValidation;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class TripService : ITripService
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserServiceIdentity _userService;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public TripService(ITripRepository tripRepository, IMapper mapper, IUserRepository userRepository
            ,IUserServiceIdentity userServiceIdentity)
        {
            _tripRepository = tripRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _userService = userServiceIdentity;
        }

        public async Task<int> AddTripAsync(CreateTripDto dto)
        {
            //var user = await _userRepository.GetByIdAsync(dto.OrginatorId);
            //var applicationUser = await _userService.GetUserByIdAsync(user.ApplicationUserId);

            //if (await _userService.GetIsActiveStatus(applicationUser.ApplicationUserId) == false || await _userService.GetBannedStatus(applicationUser.ApplicationUserId) == true)
            //    throw new BadRequestException("You can't create trip because your account is not active or you are banned.");

            var user = await _userRepository.GetByIdAsync(dto.OrginatorId);

            if (user is null)
                throw new NotFoundException("This user not found.", dto.OrginatorId);

            var applicationUser = await _userService.GetUserByIdAsync(user.ApplicationUserId);

            var tripValidator = new CreateTripDtoValidator();
            var validationResult = await tripValidator.ValidateAsync(dto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var roles = await _userService.GetRolesForUserAsync(applicationUser.ApplicationUserId);

            var trip = _mapper.Map<Trip>(dto);

            trip.ConfirmationCode = Guid.NewGuid();

            if (roles.Contains("Supervisor"))
            {
                trip.TripType = TripType.Paid;
            }
            else if (roles.Contains("Company"))
            {
                trip.TripType = TripType.Free;
            }

            trip.Status = false;

            int id = await _tripRepository.CreateAsync(trip);

            return id;
        }

        public async Task UpdateTripAsync(UpdateTripDto dto)
        {
            var tripValidator = new UpdateTripDtoValidator();
            var validationResult = await tripValidator.ValidateAsync(dto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var trip = await _tripRepository.GetByIdAsync(dto.Id);

            if (trip == null)
                throw new NotFoundException("This trip not found.", dto.Id);

            _mapper.Map(dto, trip);

            await _tripRepository.UpdateAsync(trip);
        }

        public async Task DeleteTripAsync(int id)
        {
            var trip = await _tripRepository.GetByIdAsync(id);

            if (trip is null)
                throw new NotFoundException("This trip not exists", id);

            await _tripRepository.DeleteAsync(trip);
        }

        public async Task<List<TripDto>> GetAllTripsAsync()
        {
            var trips = await _tripRepository.GetAllTripsWithDetailsAsync();

            return _mapper.Map<List<TripDto>>(trips);
        }

        public async Task<TripDto> GetTripByIdAsync(int id)
        {
            var trip = await _tripRepository.GetTripWithDetailsByIdAsync(id);

            if (trip == null)
                throw new NotFoundException("This trip not exists.", id);

            return _mapper.Map<TripDto>(trip);
        }

        public async Task ChangeStatusTripAsync(int id, bool status)
        {
            var trip = await _tripRepository.GetByIdAsync(id);

            if (trip is null)
                throw new NotFoundException("This Trip not found.", id);

            trip.Status = status;

            await _tripRepository.UpdateAsync(trip);
        }
    }
}
