using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UpdateUserDto>().ReverseMap();
            CreateMap<UserDto, UpdateUserDto>().ReverseMap();
            CreateMap<UserDto, UserForMobileApplicationDto>().ReverseMap();
            CreateMap<User, UserForMobileApplicationDto>().ReverseMap();
        }
    }
}
