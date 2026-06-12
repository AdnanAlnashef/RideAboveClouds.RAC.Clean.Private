using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos
{
    public class UpdateSponsoringCompanyDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string EmailOfficial { get; set; }
        public string OfficialNumber { get; set; }
        public string TaxNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
        public int CompanyActorId { get; set; }
        public UpdateUserDto CompanyActor { get; set; }
    }
}
