using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class SupervisorMissionProfile : Profile
    {
        public SupervisorMissionProfile()
        {
            CreateMap<SupervisorMission, SupervisorMissionDto>().ReverseMap();
            CreateMap<SupervisorMission, CreateSupervisorMissionDto>().ReverseMap();
            CreateMap<SupervisorMission, UpdateSuperMissionDto>().ReverseMap();
        }
    }
}
