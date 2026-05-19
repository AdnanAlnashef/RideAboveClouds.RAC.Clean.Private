using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class RiderPackagePlanProfile : Profile
    {
        public RiderPackagePlanProfile()
        {
            CreateMap<RiderPackagePlan, CreateRiderPackagePlanDto>().ReverseMap();
            CreateMap<RiderPackagePlan, UpdateRiderPackagePlanDto>().ReverseMap();
            CreateMap<RiderPackagePlan, RiderPackagePlanDto>().ReverseMap();
        }
    }
}
