using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.Models.TripDtos;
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
