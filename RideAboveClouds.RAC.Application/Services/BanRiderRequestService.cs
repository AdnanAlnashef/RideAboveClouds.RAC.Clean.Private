using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.BanRiderRequestValidations;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class BanRiderRequestService : IBanRiderRequestService
    {
        private readonly IBanRiderRequestRepository _banRiderRequestRepository;
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IMapper _mapper;

        public BanRiderRequestService(IBanRiderRequestRepository banRiderRequestRepository, IUserService userService,
            INotificationService notificationService, IUserServiceIdentity userServiceIdentity,
            IMapper mapper)
        {
            _banRiderRequestRepository = banRiderRequestRepository;
            _userService = userService;
            _notificationService = notificationService;
            _userServiceIdentity = userServiceIdentity;
            _mapper = mapper;
        }

        public async Task<int> CreateBanRequestAsync(CreateBanRiderRequestDto requestDto)
        {
            var validator = new CreateBanRiderRequestValidator();
            var validationResult = await validator.ValidateAsync(requestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Invalid BanRiderRequest Data", validationResult);

            var reporter = await _userService.GetUserByIdAsync(requestDto.SupervisorId);
            if (reporter == null)
                throw new NotFoundException("Supervisor not found", requestDto.SupervisorId);

            var admins = await _userService.GetAllUsersByGovernorateAdminAsync(reporter.ApplicationUserId, "Administrator");
            
            var adminId = admins.FirstOrDefault()?.Id;
            if (adminId == null || adminId == 0)
                throw new BadRequestException("No Admin found in the same governorate to handle the request.");

            var banRequest = _mapper.Map<BanRiderRequest>(requestDto);
            banRequest.AdminId = adminId.Value;
            banRequest.Status = false;

            var requestId = await _banRiderRequestRepository.CreateAsync(banRequest);

            await _notificationService.AddNotificationAsync(new CreateNotificationDto
            {
                UserId = adminId.Value,
                NotificationType = NotificationType.Ban,
                Text = $"There is a new rider ban request for Rider ID {requestDto.RiderId} that requires your review."
            });

            return requestId;
        }

        public async Task DeleteBanRequestAsync(int id)
        {
            var request = await _banRiderRequestRepository.GetByIdAsync(id);
            if (request == null)
                throw new NotFoundException("BanRiderRequest not found", id);

            await _banRiderRequestRepository.DeleteAsync(request);
        }

        public async Task<List<BanRiderRequestDto>> GetAllBanRequestsAsync()
        {
            var requests = await _banRiderRequestRepository.GetAllWithDetailsAsync();
            var requestsDto = _mapper.Map<List<BanRiderRequestDto>>(requests);

            foreach (var req in requestsDto)
            {
                req.Rider = await _userService.GetUserByIdAsync(req.RiderId);
                req.Supervisor = await _userService.GetUserByIdAsync(req.SupervisorId);
                req.Admin = await _userService.GetUserByIdAsync(req.AdminId);
            }

            return requestsDto;
        }

        public async Task<BanRiderRequestDto> GetBanRequestByIdAsync(int id)
        {
            var request = await _banRiderRequestRepository.GetByIdWithDetailsAsync(id);
            if (request == null)
                throw new NotFoundException("BanRiderRequest not found", id);

            var requestDto = _mapper.Map<BanRiderRequestDto>(request);
            requestDto.Rider = await _userService.GetUserByIdAsync(requestDto.RiderId);
            requestDto.Supervisor = await _userService.GetUserByIdAsync(requestDto.SupervisorId);
            requestDto.Admin = await _userService.GetUserByIdAsync(requestDto.AdminId);

            return requestDto;
        }

        public async Task UpdateBanRequestAsync(UpdateBanRiderRequestDto requestDto)
        {
            var validator = new UpdateBanRiderRequestValidator();
            var validationResult = await validator.ValidateAsync(requestDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Invalid BanRiderRequest Update Data", validationResult);

            var request = await _banRiderRequestRepository.GetByIdAsync(requestDto.Id);
            if (request == null)
                throw new NotFoundException("BanRiderRequest not found", requestDto.Id);

            request.Status = requestDto.Status;
            request.ReasonForReject = requestDto.ReasonForReject;

            await _banRiderRequestRepository.UpdateAsync(request);

            if (request.Status)
            {
                await _userService.ChangeBannedForUserAsync(request.RiderId, true);
                
                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    UserId = request.SupervisorId,
                    NotificationType = NotificationType.Ban,
                    Text = $"The ban request for Rider ID {request.RiderId} has been approved, and the rider has been banned successfully."
                });

                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    UserId = request.RiderId,
                    NotificationType = NotificationType.Ban,
                    Text = $"You have been banned from the system for the following reason: {request.Reason}"
                });
            }
            else
            {
                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    UserId = request.SupervisorId,
                    NotificationType = NotificationType.Ban,
                    Text = $"The ban request for Rider ID {request.RiderId} has been rejected. Reason: {request.ReasonForReject}"
                });
            }
        }
    }
}
