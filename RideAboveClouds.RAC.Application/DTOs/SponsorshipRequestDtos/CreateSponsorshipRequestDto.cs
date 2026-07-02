using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos
{
    public class CreateSponsorshipRequestDto
    {
        public SponsorshipLevel SponsorshipLevel { get; set; }
        public double Cost { get; set; }
        public int SponsoringCompanyId { get; set; }
        public int TripId { get; set; }
        public int AdminId { get; set; }
    }
}
