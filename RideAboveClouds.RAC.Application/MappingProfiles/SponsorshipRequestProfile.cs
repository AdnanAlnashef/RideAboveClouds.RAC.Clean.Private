using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class SponsorshipRequestProfile : Profile
    {
        public SponsorshipRequestProfile()
        {
            CreateMap<SponsorshipRequest, SponsorshipRequestDto>().ReverseMap();
            CreateMap<SponsorshipRequest, CreateSponsorshipRequestDto>().ReverseMap();
            CreateMap<SponsorshipRequest, UpdateSponsorshipRequestDto>().ReverseMap();
        }
    }
}
