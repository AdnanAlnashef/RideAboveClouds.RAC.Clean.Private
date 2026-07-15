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
        private readonly ISponsorshipRequestRepository _sponsorshipRequestRepository;
        private readonly ISponsoringCompanyRepository _sponsoringCompanyRepository;
        private readonly ITrackRepository _trackRepository;

        public TripService(ITripRepository tripRepository, IMapper mapper, IUserRepository userRepository
            , IUserServiceIdentity userServiceIdentity, ITripRequestService tripRequestService,
            INotificationService notificationService, ISponsorshipRequestRepository sponsorshipRequestRepository,
            ISponsoringCompanyRepository sponsoringCompanyRepository, ITrackRepository trackRepository)
        {
            _tripRepository = tripRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _userService = userServiceIdentity;
            _tripRequestService = tripRequestService;
            _notificationService = notificationService;
            _sponsorshipRequestRepository = sponsorshipRequestRepository;
            _sponsoringCompanyRepository = sponsoringCompanyRepository;
            _trackRepository = trackRepository;
        }

        public async Task<int> AddTripAsync(CreateTripDto dto, SponsorshipLevel? sponsorshipLevel = null)
        {
            var user = await _userRepository.GetByIdAsync(dto.OrginatorId);

            if (user is null)
                throw new NotFoundException("This user not found.", dto.OrginatorId);

            var userDto = await _userService.GetUserByIdAsync(user.ApplicationUserId);

            var companyEntity = await _sponsoringCompanyRepository.GetCompanyWithDetailsByUserIdAsync(user.Id);

            var isCompany = companyEntity != null;

            var tripValidator = new CreateTripDtoValidator(isCompany);
            var validationResult = await tripValidator.ValidateAsync(dto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            if (isCompany && sponsorshipLevel == null)
                throw new BadRequestException("Sponsorship level is required for company trips.");

            var trip = _mapper.Map<Trip>(dto);

            trip.ConfirmationCode = Guid.NewGuid();

            double sponsorshipCost = 0;
            if (isCompany)
            {
                var track = await _trackRepository.GetByIdAsync(dto.TrackId);
                if (track == null)
                    throw new NotFoundException("Track not found.", dto.TrackId);

                double multiplier = 0;
                switch (sponsorshipLevel.Value)
                {
                    case SponsorshipLevel.Silver:
                        multiplier = 1.0;
                        break;
                    case SponsorshipLevel.Gold:
                        multiplier = 2.0;
                        break;
                    case SponsorshipLevel.Diamond:
                        multiplier = 3.0;
                        break;
                }
                sponsorshipCost = Math.Ceiling(multiplier * track.TotalDistance * dto.RangeRiders);
            }

            if (isCompany)
            {
                trip.TripType = TripType.Free;
                trip.Cost = 0;
            }
            else
            {
                trip.TripType = TripType.Paid;
            }

            trip.Status = false;

            int tripId = await _tripRepository.CreateAsync(trip);

            var admin = await _userService.GetAdminByGovernorateAsync(userDto.GovernorateId);
            var adminDomain = await _userRepository.GetUserByApplicationUserIdAsync(admin.ApplicationUserId);

            if (admin is null || adminDomain is null)
                throw new NotFoundException("This admin was not found.", userDto.GovernorateId);

            var creatorName = userDto.DisplayName ?? $"{userDto.FirstName} {userDto.LastName}";

            if (isCompany)
            {
                var sponsorshipRequest = new SponsorshipRequest
                {
                    SponsorshipLevel = sponsorshipLevel.Value,
                    Cost = sponsorshipCost,
                    Status = false,
                    SponsoringCompanyId = companyEntity.Id,
                    TripId = tripId,
                    AdminId = adminDomain.Id
                };

                await _sponsorshipRequestRepository.CreateAsync(sponsorshipRequest);

                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    Text = $"Sponsor company {creatorName} has submitted a new sponsorship request.",
                    NotificationType = NotificationType.NewTripRequest,
                    UserId = adminDomain.Id
                });
            }
            else
            {
                var request = new CreateTripRequestDto
                {
                    AdminId = adminDomain.Id,
                    TripId = tripId
                };

                await _tripRequestService.AddTripRequestAsync(request);

                var adminsInGov = (await _userService.GetUsersAsync("Administrator"))
                    .Where(a => a.GovernorateId == userDto.GovernorateId)
                    .ToList();

                string text = $"Administrator {creatorName} has submitted a new paid trip request.";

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
            }

            return tripId;
        }

        public async Task UpdateTripAsync(UpdateTripDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.OriginatorId);

            if (user is null)
                throw new NotFoundException("This orginitor was not found.", dto.OriginatorId);

            // Determine whether the originator is a sponsoring company so that
            // validation (Cost) and trip invariants (Cost = 0 / TripType = Free)
            // match the behaviour of AddTripAsync.
            var companyEntity = await _sponsoringCompanyRepository.GetCompanyWithDetailsByUserIdAsync(user.Id);
            var isCompany = companyEntity != null;

            var tripValidator = new UpdateTripDtoValidator(isCompany);
            var validationResult = await tripValidator.ValidateAsync(dto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var trip = await _tripRepository.GetByIdAsync(dto.Id);

            if (trip == null)
                throw new NotFoundException("This trip not found.", dto.Id);

            var userDto = await _userService.GetUserByIdAsync(user.ApplicationUserId);

            _mapper.Map(dto, trip);

            // Keep trip type/cost in sync with the originator's nature, exactly
            // as done at creation time in AddTripAsync.
            if (isCompany)
            {
                trip.TripType = TripType.Free;
                trip.Cost = 0;
            }
            else
            {
                trip.TripType = TripType.Paid;
            }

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

        public async Task<List<TripDto>> GetAllFreeAcceptedTripsAsync(int? governorateId = null)
        {
            var trips = await _tripRepository.GetAllFreeAcceptedTripsAsync();

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            if (governorateId is not null)
                tripsDto = tripsDto.Where(tripsDto => tripsDto.User.GovernorateId == governorateId).ToList();

            return tripsDto;
        }

        public async Task<List<TripDto>> GetAllPaidAcceptedTripsAsync(int? governorateId = null)
        {
            var trips = await _tripRepository.GetAllPaidAcceptedTripsAsync();

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            if (governorateId is not null)
                tripsDto = tripsDto.Where(tripsDto => tripsDto.User.GovernorateId == governorateId).ToList();

            return tripsDto;
        }

        public async Task<List<TripDto>> GetCompletedTripsByRiderIdAsync(int riderId)
        {
            var rider = await _userRepository.GetByIdAsync(riderId);

            if (rider is null)
                throw new NotFoundException("This rider was not found.", riderId);

            var trips = await _tripRepository.GetCompletedTripsByRiderIdAsync(riderId);

            var tripsDto = _mapper.Map<List<TripDto>>(trips);

            foreach (var trip in tripsDto)
                trip.User = await _userService.GetUserByIdAsync(trip.User.ApplicationUserId);

            return tripsDto;
        }
    }
}
