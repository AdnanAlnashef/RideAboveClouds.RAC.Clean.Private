using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class TrackProfile : Profile
    {
        public TrackProfile()
        {
            CreateMap<Track, TrackDto>().ReverseMap();
            CreateMap<Track, UpdateTrackDto>().ReverseMap();
        }
    }
}
