using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.TripReviewDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class TripReviewProfile : Profile
    {
        public TripReviewProfile()
        {
            CreateMap<CreateTripReviewDto, TripReview>().ReverseMap();
            CreateMap<UpdateTripReviewDto, TripReview>().ReverseMap();
            CreateMap<TripReview, TripReviewDto>().ReverseMap();
        }
    }
}
