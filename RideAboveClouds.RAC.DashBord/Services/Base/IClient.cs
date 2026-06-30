
namespace RideAboveClouds.RAC.DashBord.Services.Base
{
    public partial interface IClient
    {
        Task<ICollection<NotificationDto>> GetUserNotificationsAsync(int userId, CancellationToken cancellationToken = default);
        Task DeleteNotificationAsync(int id, CancellationToken cancellationToken = default);
    }
}
