using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class TrackProfile : Profile
    {
        public TrackProfile()
        {
            CreateMap<TrackDto, Track>()
                .ForMember(d => d.StartingPoint, o => o.Ignore())
                .ForMember(d => d.EndingPoint, o => o.Ignore())
                .ReverseMap();
            CreateMap<Track, UpdateTrackDto>().ReverseMap();
        }
    }
}
