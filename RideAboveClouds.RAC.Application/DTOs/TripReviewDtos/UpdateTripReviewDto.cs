namespace RideAboveClouds.RAC.Application.DTOs.TripReviewDtos
{
    public class UpdateTripReviewDto
    {
        public int Id { get; set; }
        public int StarsNumber { get; set; }
        public string Comment { get; set; }
        public int SubscriberId { get; set; }
        public int TripId { get; set; }
    }
}
