using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class PenaltyProfile : Profile
    {
        public PenaltyProfile()
        {
            CreateMap<CreatePenaltyDto, Penalty>().ReverseMap();
            CreateMap<PenaltyDto, Penalty>().ReverseMap();
            CreateMap<UpdatePenaltyDto, Penalty>().ReverseMap();
        }
    }
}
