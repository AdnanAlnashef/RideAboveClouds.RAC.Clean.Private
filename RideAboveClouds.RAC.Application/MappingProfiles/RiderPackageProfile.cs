using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class RiderPackageProfile : Profile
    {
        public RiderPackageProfile()
        {
            CreateMap<RiderPackage, RiderPackageDto>().ReverseMap();
            CreateMap<CreateRiderPackageDto, RiderPackage>().ReverseMap();
        }
    }
}
