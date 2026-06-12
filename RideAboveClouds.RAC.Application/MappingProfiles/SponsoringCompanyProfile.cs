using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class SponsoringCompanyProfile : Profile
    {
        public SponsoringCompanyProfile()
        {
            CreateMap<SponsoringCompany, SponsoringCompanyDto>().ReverseMap();
            CreateMap<SponsoringCompany, UpdateSponsoringCompanyDto>().ReverseMap();
        }
    }
}
