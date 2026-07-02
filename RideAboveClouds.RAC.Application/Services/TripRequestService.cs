using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.TripRequestValidation;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class TripRequestService : ITripRequestService
    {
        private readonly ITripRequestRepository _tripRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITripRepository _tripRepository;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public TripRequestService(ITripRequestRepository tripRequestRepository, IUserRepository userRepository, 
            ITripRepository tripRepository, INotificationService notificationService, IMapper mapper,
            IUserServiceIdentity userServiceIdentity)
        {
            _tripRequestRepository = tripRequestRepository;
            _userRepository = userRepository;
            _tripRepository = tripRepository;
            _notificationService = notificationService;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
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

            var wasApproved = existing.Status;
            var isApprovedNow = tripRequestDto.Status;

            if (tripRequestDto.Status == true)
                await _tripRepository.ChangeStatusForTripAsync(tripRequestDto.TripId, true);

            _mapper.Map(tripRequestDto, existing);

            await _tripRequestRepository.UpdateAsync(existing);

            if (!wasApproved && isApprovedNow)
            {
                await SendTripStatusNotifications(existing.Id, true);
            }
            else if (existing.Status == false && !string.IsNullOrEmpty(existing.ReasonForReject))
            {
                await SendTripStatusNotifications(existing.Id, false);
            }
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

            var requestsDto = _mapper.Map<List<TripRequestDto>>(requests);

            foreach (var req in requestsDto)
            {
                var id = req.Trip.User.Id;
                var exp = req.Trip.User.ExperianceYears;
                var id2 = req.Trip.User.Id;
                var exp2 = req.Trip.User.ExperianceYears;
                req.Trip.User = await _userServiceIdentity.GetUserByIdAsync(req.Trip.User.ApplicationUserId);
                req.Admin = await _userServiceIdentity.GetUserByIdAsync(req.Admin.ApplicationUserId);
                req.Trip.User.Id = id;
                req.Trip.User.ExperianceYears = exp;
                req.Admin.Id = id2;
                req.Admin.ExperianceYears = exp2;
            }

            var currentUserId = _userServiceIdentity.UserId;
            if (!string.IsNullOrEmpty(currentUserId))
            {
                var currentUserRoles = await _userServiceIdentity.GetRolesForUserAsync(currentUserId);
                if (currentUserRoles.Contains("Supervisor") || currentUserRoles.Contains("Administrator") || currentUserRoles.Contains("Company"))
                {
                    var currentUser = await _userServiceIdentity.GetUserByIdAsync(currentUserId);
                    var currentGovId = currentUser.GovernorateId;

                    requestsDto = requestsDto.Where(req => req.Trip?.User?.GovernorateId == currentGovId).ToList();
                }
            }

            return requestsDto;
        }

        public async Task<TripRequestDto> GetTripRequestByIdAsync(int id)
        {
            var request = await _tripRequestRepository.GetTripRequestWithDetailsByIdAsync(id);

            if (request is null)
                throw new NotFoundException("Trip request not found.", id);

            var requestDto = _mapper.Map<TripRequestDto>(request);

            var userId = request.Trip.User.Id;
            var exp = request.Trip.User.ExperianceYears;
            var userId2 = request.Trip.User.Id;
            var exp2 = request.Trip.User.ExperianceYears;
            requestDto.Trip.User = await _userServiceIdentity.GetUserByIdAsync(request.Trip.User.ApplicationUserId);
            requestDto.Admin = await _userServiceIdentity.GetUserByIdAsync(requestDto.Admin.ApplicationUserId);
            requestDto.Trip.User.Id = userId;
            requestDto.Trip.User.ExperianceYears = exp;
            requestDto.Admin.Id = userId2;
            requestDto.Admin.ExperianceYears = exp2;

            return requestDto;
        }

        public async Task ChangeStatusForTripRequestAsync(int tripRequestId, bool status)
        {
            var request = await _tripRequestRepository.GetByIdAsync(tripRequestId);

            if (request is null)
                throw new NotFoundException("This request not found.", tripRequestId);

            var wasStatusChanged = request.Status != status;
            request.Status = status;

            if (status == true)
                await _tripRepository.ChangeStatusForTripAsync(request.TripId, true);

            await _tripRequestRepository.UpdateAsync(request);

            if (wasStatusChanged)
            {
                await SendTripStatusNotifications(tripRequestId, status);
            }
        }

        private async Task SendTripStatusNotifications(int tripRequestId, bool isApproved)
        {
            var request = await _tripRequestRepository.GetTripRequestWithDetailsByIdAsync(tripRequestId);
            if (request == null) return;

            var trip = await _tripRepository.GetTripWithDetailsByIdAsync(request.TripId);
            if (trip == null) return;

            if (isApproved)
            {
                var allUsers = await _userRepository.GetAllAsync();
                var trackName = (trip.Track != null && trip.Track.StartingPoint != null && trip.Track.EndingPoint != null)
                    ? $"{trip.Track.StartingPoint.Name} to {trip.Track.EndingPoint.Name}"
                    : "Not specified";
                var rangeRiders = trip.RangeRiders;
                var dateTime = trip.DateTime.ToString("g");
                var cost = trip.Cost;

                string textForAll;
                if (trip.TripType == TripType.Free)
                {
                    textForAll = $"New free trip! Route: {trackName}, Capacity: {rangeRiders}, Date: {dateTime}.";
                }
                else
                {
                    textForAll = $"New trip! Route: {trackName}, Cost: {cost}, Capacity: {rangeRiders}, Date: {dateTime}.";
                }

                foreach (var user in allUsers)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = textForAll,
                        NotificationType = trip.TripType == TripType.Free ? NotificationType.FreeTrip : NotificationType.NewTrip,
                        UserId = user.Id
                    });
                }

                string textForCreator = $"Your trip request has been approved successfully! Route: {trackName}.";
                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    Text = textForCreator,
                    NotificationType = NotificationType.TripAccepted,
                    UserId = trip.OrginatorId
                });
            }
            else
            {
                string reasonText = string.IsNullOrEmpty(request.ReasonForReject)
                    ? ""
                    : $" Reason: {request.ReasonForReject}";

                string textForCreator = $"Your trip request has been rejected by the administration.{reasonText}";

                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    Text = textForCreator,
                    NotificationType = NotificationType.TripRejected,
                    UserId = trip.OrginatorId
                });
            }
        }
    }
}
