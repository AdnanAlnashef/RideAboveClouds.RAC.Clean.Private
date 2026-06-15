namespace RideAboveClouds.RAC.Application.DTOs.TripReviewDtos
{
    public class CreateTripReviewDto
    {
        public int StarsNumber { get; set; }
        public string Comment { get; set; }
        public int SubscriberId { get; set; }
        public int TripId { get; set; }
    }
}
