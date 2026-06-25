using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class TripRequestProfile : Profile
    {
        public TripRequestProfile()
        {
            CreateMap<TripRequest, TripRequestDto>().ReverseMap();
            CreateMap<TripRequest, CreateTripRequestDto>().ReverseMap();
            CreateMap<TripRequest, UpdateTripRequestDto>().ReverseMap();
        }
    }
}
