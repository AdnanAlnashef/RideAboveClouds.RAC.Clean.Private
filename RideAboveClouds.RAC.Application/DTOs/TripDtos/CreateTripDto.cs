
namespace RideAboveClouds.RAC.Application.DTOs.TripDtos
{
    public class CreateTripDto
    {
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public DateTime DateTime { get; set; }
        public bool Status { get; set; }
        public int OrginatorId { get; set; }
        public int TrackId { get; set; }
    }
}
