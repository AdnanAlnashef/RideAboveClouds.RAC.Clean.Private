using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ShopeProfile : Profile
    {
        public ShopeProfile()
        {
            CreateMap<Shope, ShopeDto>().ReverseMap();
            CreateMap<Shope, CreateShopeDto>().ReverseMap();
            CreateMap<Shope, UpdateShopeDto>().ReverseMap();
        }
    }
}
