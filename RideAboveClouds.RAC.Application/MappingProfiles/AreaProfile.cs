using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class AreaProfile : Profile
    {
        public AreaProfile()
        {
            CreateMap<AreaDto, Area>().ReverseMap();
            CreateMap<Area, CreateAreaDto>().ReverseMap();
        }
    }
}
