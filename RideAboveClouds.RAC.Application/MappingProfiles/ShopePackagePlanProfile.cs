using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ShopePackagePlanProfile : Profile
    {
        public ShopePackagePlanProfile()
        {
            CreateMap<ShopePackagePlan, ShopePackagePlanDto>().ReverseMap();
            CreateMap<ShopePackagePlan, CreateShopePackagePlanDto>().ReverseMap();
            CreateMap<ShopePackagePlan, UpdateShopePackagePlanDto>().ReverseMap();
        }
    }
}
