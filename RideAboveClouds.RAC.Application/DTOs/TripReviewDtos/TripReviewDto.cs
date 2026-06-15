using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.TripReviewDtos
{
    public class TripReviewDto
    {
        public int Id { get; set; }
        public int StarsNumber { get; set; }
        public string Comment { get; set; }
        public int SubscriberId { get; set; }
        public UserDto Subscriber { get; set; }
        public int TripId { get; set; }
        public TripDto Trip { get; set; }
    }
}