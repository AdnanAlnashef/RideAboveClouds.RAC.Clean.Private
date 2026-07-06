using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class BanRiderRequestProfile : Profile
    {
        public BanRiderRequestProfile()
        {
            CreateMap<BanRiderRequest, BanRiderRequestDto>().ReverseMap();
            CreateMap<BanRiderRequest, CreateBanRiderRequestDto>().ReverseMap();
            CreateMap<BanRiderRequest, UpdateBanRiderRequestDto>().ReverseMap();
        }
    }
}
