using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ShopePackageProfile : Profile
    {
        public ShopePackageProfile()
        {
            CreateMap<ShopePackage, ShopePackageDto>().ReverseMap();
            CreateMap<ShopePackage, CreateShopePackageDto>().ReverseMap();
        }
    }
}
