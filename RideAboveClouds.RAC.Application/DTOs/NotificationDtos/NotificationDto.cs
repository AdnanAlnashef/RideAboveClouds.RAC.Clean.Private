using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.NotificationDtos
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public NotificationType NotificationType { get; set; }
        public int UserId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
