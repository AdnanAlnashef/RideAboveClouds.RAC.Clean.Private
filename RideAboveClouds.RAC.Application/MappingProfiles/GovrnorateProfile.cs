using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class GovrnorateProfile : Profile
    {
        public GovrnorateProfile()
        {
            CreateMap<Governorate, GovernorateDto>().ReverseMap();
        }
    }
}
