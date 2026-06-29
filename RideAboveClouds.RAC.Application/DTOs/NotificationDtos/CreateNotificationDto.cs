using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.NotificationDtos
{
    public class CreateNotificationDto
    {
        public string Text { get; set; }
        public NotificationType NotificationType { get; set; }
        public int UserId { get; set; }
    }
}
