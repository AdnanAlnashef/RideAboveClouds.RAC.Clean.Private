using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetUserNotificationsAsync(int userId);
        Task<NotificationDto> GetNotificationByIdAsync(int id);
        Task<int> AddNotificationAsync(CreateNotificationDto createNotificationDto);
        Task DeleteNotificationAsync(int id);
    }
}
