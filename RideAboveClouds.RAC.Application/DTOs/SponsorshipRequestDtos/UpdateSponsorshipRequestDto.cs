using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos
{
    public class UpdateSponsorshipRequestDto
    {
        public int Id { get; set; }
        public SponsorshipLevel SponsorshipLevel { get; set; }
        public double Cost { get; set; }
        public bool Status { get; set; }
        public bool PaymentStatus { get; set; }
        public string? ReasonForReject { get; set; }
        public int SponsoringCompanyId { get; set; }
        public int TripId { get; set; }
        public int AdminId { get; set; }
    }
}
