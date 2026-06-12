using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos
{
    public class SubscriptionTripDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public int SubscriberId { get; set; }
        public int TripId { get; set; }
        public UserDto Subscriber { get; set; }
        public TripDto Trip { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
