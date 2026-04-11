using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCashPoint;
using RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCompany;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<RegisterCompanyCommand, CompanyRegistrationRequest>().ReverseMap();
            CreateMap<RegisterCompanyCommand, SponsoringCompany>().ReverseMap();

            CreateMap<RegisterPaymentPointCommand, PaymentPointRegistrationRequest>().ReverseMap();
            CreateMap<RegisterPaymentPointCommand, PaymentPoint>().ReverseMap();
        }
    }
}
