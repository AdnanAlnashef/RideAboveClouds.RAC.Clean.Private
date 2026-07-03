using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos
{
    public class SponsorshipRequestDto
    {
        public int Id { get; set; }
        public SponsorshipLevel SponsorshipLevel { get; set; }
        public double Cost { get; set; }
        public bool Status { get; set; }
        public bool PaymentStatus { get; set; }
        public string? ReasonForReject { get; set; }
        public int SponsoringCompanyId { get; set; }
        public SponsoringCompanyDto SponsoringCompany { get; set; }
        public int TripId { get; set; }
        public TripDto Trip { get; set; }
        public int AdminId { get; set; }
        public UserDto Admin { get; set; }
    }
}
