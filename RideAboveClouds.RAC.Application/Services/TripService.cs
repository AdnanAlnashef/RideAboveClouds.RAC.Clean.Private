using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;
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
        private readonly ITripRequestService _tripRequestService;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public TripService(ITripRepository tripRepository, IMapper mapper, IUserRepository userRepository
            ,IUserServiceIdentity userServiceIdentity, ITripRequestService tripRequestService,
            INotificationService notificationService)
        {
            _tripRepository = tripRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _userService = userServiceIdentity;
            _tripRequestService = tripRequestService;
            _notificationService = notificationService;
        }

        public async Task<int> AddTripAsync(CreateTripDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.OrginatorId);

            if (user is null)
                throw new NotFoundException("This user not found.", dto.OrginatorId);

            var userDto = await _userService.GetUserByIdAsync(user.ApplicationUserId);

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
                trip.Cost = 0;
            }
            else throw new BadRequestException("Create Trip failed.");

            trip.Status = false;

            int tripId = await _tripRepository.CreateAsync(trip);

            var admin = await _userService.GetAdminByGovernorateAsync(userDto.GovernorateId);
            var adminDomain = await _userRepository.GetUserByApplicationUserIdAsync(admin.ApplicationUserId);

            if (admin is null)
                throw new NotFoundException("This admin was not found.", userDto.GovernorateId);

            var request = new CreateTripRequestDto
            {
                AdminId = adminDomain.Id,
                TripId = tripId
            };

            await _tripRequestService.AddTripRequestAsync(request);

            var adminsInGov = (await _userService.GetUsersAsync("Administrator"))
                .Where(a => a.GovernorateId == userDto.GovernorateId)
                .ToList();

            var creatorName = userDto.DisplayName ?? $"{userDto.FirstName} {userDto.LastName}";
            string text = "";
            if (roles.Contains("Supervisor"))
            {
                text = $"Administrator {creatorName} has submitted a new paid trip request.";
            }
            else if (roles.Contains("Company"))
            {
                text = $"Sponsor company {creatorName} has submitted a new free trip request.";
            }

            foreach (var adminDto in adminsInGov)
            {
                var adminDomainUser = await _userRepository.GetUserByApplicationUserIdAsync(adminDto.ApplicationUserId);
                if (adminDomainUser != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = text,
                        NotificationType = NotificationType.NewTripRequest,
                        UserId = adminDomainUser.Id
                    });
                }
            }

            return tripId;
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

            var user = await _userRepository.GetByIdAsync(dto.OriginatorId);

            if (user is null)
                throw new NotFoundException("This orginitor was not found.", dto.OriginatorId);

            var userDto = await _userService.GetUserByIdAsync(user.ApplicationUserId);

            _mapper.Map(dto, trip);

            var admin = await _userService.GetAdminByGovernorateAsync(userDto.GovernorateId);
            var adminDomain = await _userRepository.GetUserByApplicationUserIdAsync(admin.ApplicationUserId);

            var request = new CreateTripRequestDto
            {
                AdminId = adminDomain.Id,
                TripId = dto.Id
            };

            await _tripRequestService.AddTripRequestAsync(request);

            trip.Status = false;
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

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            return tripsDto;
        }

        public async Task<TripDto> GetTripByIdAsync(int id)
        {
            var trip = await _tripRepository.GetTripWithDetailsByIdAsync(id);

            if (trip == null)
                throw new NotFoundException("This trip not exists.", id);

            var tripDto = _mapper.Map<TripDto>(trip);

            tripDto.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            return tripDto;
        }

        public async Task ChangeStatusTripAsync(int id, bool status)
        {
            var trip = await _tripRepository.GetByIdAsync(id);

            if (trip is null)
                throw new NotFoundException("This Trip not found.", id);

            trip.Status = status;

            await _tripRepository.UpdateAsync(trip);
        }

        public async Task<List<TripDto>> GetAllFreeAcceptedTripsAsync()
        {
            var trips = await _tripRepository.GetAllFreeAcceptedTripsAsync();

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            return tripsDto;
        }

        public async Task<List<TripDto>> GetAllPaidAcceptedTripsAsync()
        {
            var trips = await _tripRepository.GetAllPaidAcceptedTripsAsync();

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            return tripsDto;
        }
    }
}
