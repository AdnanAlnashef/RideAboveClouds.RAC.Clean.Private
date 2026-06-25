namespace RideAboveClouds.RAC.Application.DTOs.TripRequestDtos
{
    public class UpdateTripRequestDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int AdminId { get; set; }
        public int TripId { get; set; }
    }
}
