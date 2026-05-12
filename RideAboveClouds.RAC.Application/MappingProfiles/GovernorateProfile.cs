using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class GovernorateProfile : Profile
    {
        public GovernorateProfile()
        {
            CreateMap<Governorate, GovernorateDto>().ReverseMap();
            CreateMap<Governorate, CreateGovernorateDto>().ReverseMap();
        }
    }
}
