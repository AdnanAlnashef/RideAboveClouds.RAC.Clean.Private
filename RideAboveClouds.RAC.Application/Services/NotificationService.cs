using AutoMapper;
using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.NotificationValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly INotificationHubService _notificationHubService;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository notificationRepository, 
            INotificationHubService notificationHubService, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _notificationHubService = notificationHubService;
            _mapper = mapper;
        }

        public async Task<int> AddNotificationAsync(CreateNotificationDto createNotificationDto)
        {
            var validator = new CreateNotificationDtoValidator();
            var validationResult = await validator.ValidateAsync(createNotificationDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var notificationDomain = _mapper.Map<Notification>(createNotificationDto);
            var id = await _notificationRepository.CreateAsync(notificationDomain);

            var createdNotification = await _notificationRepository.GetByIdAsync(id);
            var notificationDto = _mapper.Map<NotificationDto>(createdNotification);

            await _notificationHubService.SendNotificationToUser(createNotificationDto.UserId, notificationDto);

            return id;
        }

        public async Task DeleteNotificationAsync(int id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification is null)
                throw new NotFoundException("This notification was not found.", id);

            await _notificationRepository.DeleteAsync(notification);
        }

        public async Task<NotificationDto> GetNotificationByIdAsync(int id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification is null)
                throw new NotFoundException("This notification was not found.", id);

            return _mapper.Map<NotificationDto>(notification);
        }

        public async Task<List<NotificationDto>> GetUserNotificationsAsync(int userId)
        {
            var allNotifications = await _notificationRepository.GetAllAsync();
            var userNotifications = allNotifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();

            return _mapper.Map<List<NotificationDto>>(userNotifications);
        }
    }
}
