using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.SponsorshipRequestValidation;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class SponsorshipRequestService : ISponsorshipRequestService
    {
        private readonly ISponsorshipRequestRepository _sponsorshipRequestRepository;
        private readonly ISponsoringCompanyRepository _sponsoringCompanyRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly INotificationService _notificationService;

        public SponsorshipRequestService(ISponsorshipRequestRepository sponsorshipRequestRepository,
            ISponsoringCompanyRepository sponsoringCompanyRepository, ITripRepository tripRepository,
            IUserRepository userRepository, IMapper mapper, IUserServiceIdentity userServiceIdentity,
            INotificationService notificationService)
        {
            _sponsorshipRequestRepository = sponsorshipRequestRepository;
            _sponsoringCompanyRepository = sponsoringCompanyRepository;
            _tripRepository = tripRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
            _notificationService = notificationService;
        }

        public async Task<int> AddSponsorshipRequestAsync(CreateSponsorshipRequestDto sponsorshipRequestDto)
        {
            var validator = new CreateSponsorshipRequestDtoValidator();
            var validationResult = await validator.ValidateAsync(sponsorshipRequestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var company = await _sponsoringCompanyRepository.GetByIdAsync(sponsorshipRequestDto.SponsoringCompanyId);
            if (company is null)
                throw new NotFoundException("Sponsoring company not found.", sponsorshipRequestDto.SponsoringCompanyId);

            var trip = await _tripRepository.GetByIdAsync(sponsorshipRequestDto.TripId);
            if (trip is null)
                throw new NotFoundException("Trip not found.", sponsorshipRequestDto.TripId);

            var admin = await _userRepository.GetByIdAsync(sponsorshipRequestDto.AdminId);
            if (admin is null)
                throw new NotFoundException("Admin user not found.", sponsorshipRequestDto.AdminId);

            var sponsorshipRequest = _mapper.Map<SponsorshipRequest>(sponsorshipRequestDto);
            sponsorshipRequest.Status = false;

            return await _sponsorshipRequestRepository.CreateAsync(sponsorshipRequest);
        }

        public async Task UpdateSponsorshipRequestAsync(UpdateSponsorshipRequestDto sponsorshipRequestDto)
        {
            var validator = new UpdateSponsorshipRequestDtoValidator();
            var validationResult = await validator.ValidateAsync(sponsorshipRequestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var existing = await _sponsorshipRequestRepository.GetSponsorshipRequestWithDetailsByIdAsync(sponsorshipRequestDto.Id);
            if (existing is null)
                throw new NotFoundException("Sponsorship request not found.", sponsorshipRequestDto.Id);

            var company = await _sponsoringCompanyRepository.GetByIdAsync(sponsorshipRequestDto.SponsoringCompanyId);
            if (company is null)
                throw new NotFoundException("Sponsoring company not found.", sponsorshipRequestDto.SponsoringCompanyId);

            var trip = await _tripRepository.GetByIdAsync(sponsorshipRequestDto.TripId);
            if (trip is null)
                throw new NotFoundException("Trip not found.", sponsorshipRequestDto.TripId);

            var admin = await _userRepository.GetByIdAsync(sponsorshipRequestDto.AdminId);
            if (admin is null)
                throw new NotFoundException("Admin user not found.", sponsorshipRequestDto.AdminId);

            var oldStatus = existing.Status;
            var oldReason = existing.ReasonForReject;
            var oldPaymentStatus = existing.PaymentStatus;

            var newStatus = sponsorshipRequestDto.Status;
            var newReason = sponsorshipRequestDto.ReasonForReject;
            var newPaymentStatus = sponsorshipRequestDto.PaymentStatus;

            _mapper.Map(sponsorshipRequestDto, existing);

            await _sponsorshipRequestRepository.UpdateAsync(existing);

            bool statusChanged = oldStatus != newStatus;
            bool rejectStateChanged = !newStatus && string.IsNullOrEmpty(oldReason) && !string.IsNullOrEmpty(newReason);

            if (statusChanged || rejectStateChanged)
            {
                var statusText = newStatus ? "approved" : "rejected";
                var notificationType = newStatus ? NotificationType.TripAccepted : NotificationType.TripRejected;

                if (existing.SponsoringCompany != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Your sponsorship request for trip ID {existing.TripId} has been {statusText}.",
                        NotificationType = notificationType,
                        UserId = existing.SponsoringCompany.CompanyActorId
                    });
                }
            }

            if (!oldPaymentStatus && newPaymentStatus)
            {
                await _tripRepository.ChangeStatusForTripAsync(existing.TripId, true);

                if (existing.SponsoringCompany != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Payment for sponsorship request of trip ID {existing.TripId} has been completed successfully. The trip is now active.",
                        NotificationType = NotificationType.TripAccepted,
                        UserId = existing.SponsoringCompany.CompanyActorId
                    });
                }

                if (existing.Trip != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Your trip ID {existing.TripId} is now active because the sponsoring company has completed the payment.",
                        NotificationType = NotificationType.TripAccepted,
                        UserId = existing.Trip.OrginatorId
                    });
                }
            }
        }

        public async Task DeleteSponsorshipRequestAsync(int id)
        {
            var existing = await _sponsorshipRequestRepository.GetByIdAsync(id);
            if (existing is null)
                throw new NotFoundException("Sponsorship request not found.", id);

            await _sponsorshipRequestRepository.DeleteAsync(existing);
        }

        public async Task<List<SponsorshipRequestDto>> GetAllSponsorshipRequestsAsync()
        {
            var requests = await _sponsorshipRequestRepository.GetAllSponsorshipRequestsWithDetailsAsync();
            var requestsDto = _mapper.Map<List<SponsorshipRequestDto>>(requests);

            foreach (var req in requestsDto)
            {
                if (req.Admin != null)
                {
                    var id = req.Admin.Id;
                    var exp = req.Admin.ExperianceYears;
                    var appId = req.Admin.ApplicationUserId;
                    req.Admin = await _userServiceIdentity.GetUserByIdAsync(req.Admin.ApplicationUserId);
                    req.Admin.Id = id;
                    req.Admin.ApplicationUserId = appId;
                    req.Admin.ExperianceYears = exp;
                }

                if (req.Trip?.User != null)
                {
                    var id = req.Trip.User.Id;
                    var exp = req.Trip.User.ExperianceYears;
                    var appId = req.Trip.User.ApplicationUserId;
                    req.Trip.User = await _userServiceIdentity.GetUserByIdAsync(req.Trip.User.ApplicationUserId);
                    req.Trip.User.Id = id;
                    req.Trip.User.ApplicationUserId = appId;
                    req.Trip.User.ExperianceYears = exp;
                }

                if (req.SponsoringCompany?.CompanyActor != null)
                {
                    var id = req.SponsoringCompany.CompanyActor.Id;
                    var exp = req.SponsoringCompany.CompanyActor.ExperianceYears;
                    var appId = req.SponsoringCompany.CompanyActor.ApplicationUserId;
                    req.SponsoringCompany.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(req.SponsoringCompany.CompanyActor.ApplicationUserId);
                    req.SponsoringCompany.CompanyActor.Id = id;
                    req.SponsoringCompany.CompanyActor.ApplicationUserId = appId;
                    req.SponsoringCompany.CompanyActor.ExperianceYears = exp;
                }
            }

            var currentUserId = _userServiceIdentity.UserId;
            if (!string.IsNullOrEmpty(currentUserId))
            {
                var currentUserRoles = await _userServiceIdentity.GetRolesForUserAsync(currentUserId);
                if (currentUserRoles.Contains("Administrator") || currentUserRoles.Contains("Company"))
                {
                    var currentUser = await _userServiceIdentity.GetUserByIdAsync(currentUserId);
                    var currentGovId = currentUser.GovernorateId;

                    requestsDto = requestsDto.Where(req => req.SponsoringCompany?.CompanyActor?.GovernorateId == currentGovId).ToList();
                }
            }

            return requestsDto;
        }

        public async Task<SponsorshipRequestDto> GetSponsorshipRequestByIdAsync(int id)
        {
            var request = await _sponsorshipRequestRepository.GetSponsorshipRequestWithDetailsByIdAsync(id);
            if (request is null)
                throw new NotFoundException("Sponsorship request not found.", id);

            var requestDto = _mapper.Map<SponsorshipRequestDto>(request);

            if (requestDto.Admin != null)
            {
                var adminId = requestDto.Admin.Id;
                var exp = requestDto.Admin.ExperianceYears;
                var appId = requestDto.Admin.ApplicationUserId;
                requestDto.Admin = await _userServiceIdentity.GetUserByIdAsync(requestDto.Admin.ApplicationUserId);
                requestDto.Admin.Id = adminId;
                requestDto.Admin.ApplicationUserId = appId;
                requestDto.Admin.ExperianceYears = exp;
            }

            if (requestDto.Trip?.User != null)
            {
                var userId = requestDto.Trip.User.Id;
                var exp = requestDto.Trip.User.ExperianceYears;
                var appId = requestDto.Trip.User.ApplicationUserId;
                requestDto.Trip.User = await _userServiceIdentity.GetUserByIdAsync(requestDto.Trip.User.ApplicationUserId);
                requestDto.Trip.User.Id = userId;
                requestDto.Trip.User.ApplicationUserId = appId;
                requestDto.Trip.User.ExperianceYears = exp;
            }

            if (requestDto.SponsoringCompany?.CompanyActor != null)
            {
                var actorId = requestDto.SponsoringCompany.CompanyActor.Id;
                var exp = requestDto.SponsoringCompany.CompanyActor.ExperianceYears;
                var appId = requestDto.SponsoringCompany.CompanyActor.ApplicationUserId;
                requestDto.SponsoringCompany.CompanyActor = await _userServiceIdentity.GetUserByIdAsync(requestDto.SponsoringCompany.CompanyActor.ApplicationUserId);
                requestDto.SponsoringCompany.CompanyActor.Id = actorId;
                requestDto.SponsoringCompany.CompanyActor.ApplicationUserId = appId;
                requestDto.SponsoringCompany.CompanyActor.ExperianceYears = exp;
            }

            return requestDto;
        }

        public async Task ChangeStatusForSponsorshipRequestAsync(int id, bool status)
        {
            var request = await _sponsorshipRequestRepository.GetSponsorshipRequestWithDetailsByIdAsync(id);
            if (request is null)
                throw new NotFoundException("Sponsorship request not found.", id);

            var oldStatus = request.Status;
            request.Status = status;

            await _sponsorshipRequestRepository.UpdateAsync(request);

            bool statusChanged = oldStatus != status;
            bool isRejectionFromPending = !status && !oldStatus;

            if (statusChanged || isRejectionFromPending)
            {
                var statusText = status ? "approved" : "rejected";
                var notificationType = status ? NotificationType.TripAccepted : NotificationType.TripRejected;

                if (request.SponsoringCompany != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Your sponsorship request for trip ID {request.TripId} has been {statusText}.",
                        NotificationType = notificationType,
                        UserId = request.SponsoringCompany.CompanyActorId
                    });
                }
            }
        }

        public async Task ChangePaymentStatusForSponsorshipRequestAsync(int id, bool paymentStatus)
        {
            var request = await _sponsorshipRequestRepository.GetSponsorshipRequestWithDetailsByIdAsync(id);
            if (request is null)
                throw new NotFoundException("Sponsorship request not found.", id);

            var oldPaymentStatus = request.PaymentStatus;
            request.PaymentStatus = paymentStatus;

            await _sponsorshipRequestRepository.UpdateAsync(request);

            if (!oldPaymentStatus && paymentStatus)
            {
                await _tripRepository.ChangeStatusForTripAsync(request.TripId, true);

                if (request.SponsoringCompany != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Payment for sponsorship request of trip ID {request.TripId} has been completed successfully. The trip is now active.",
                        NotificationType = NotificationType.TripAccepted,
                        UserId = request.SponsoringCompany.CompanyActorId
                    });
                }

                if (request.Trip != null)
                {
                    await _notificationService.AddNotificationAsync(new CreateNotificationDto
                    {
                        Text = $"Your trip ID {request.TripId} is now active because the sponsoring company has completed the payment.",
                        NotificationType = NotificationType.TripAccepted,
                        UserId = request.Trip.OrginatorId
                    });
                }
            }
        }
    }
}
