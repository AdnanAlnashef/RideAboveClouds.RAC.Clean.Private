using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
  public class TripProfile:Profile
    {
        public TripProfile()
        {
            CreateMap<Trip, TripDto>();
            CreateMap<CreateTripDto, Trip>();
            CreateMap<UpdateTripDto, Trip>();
        }
    }
}
