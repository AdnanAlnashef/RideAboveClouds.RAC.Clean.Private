using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface INotificationHubService
    {
        Task SendNotificationToUser(int userId, NotificationDto notification);
        Task SendNotificationToAll(NotificationDto notification);
    }
}
