using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class SubscriptionTripProfile : Profile
    {
        public SubscriptionTripProfile()
        {
            CreateMap<SubscriptionTrip, SubscriptionTripDto>().ReverseMap();
            CreateMap<CreateSubscriptionTripDto, SubscriptionTrip>().ReverseMap();
        }
    }
}
