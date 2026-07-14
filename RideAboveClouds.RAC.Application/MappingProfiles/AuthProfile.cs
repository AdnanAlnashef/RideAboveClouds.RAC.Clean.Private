using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<CompanyRegistrationRequest, SponsoringCompany>().ReverseMap();
            CreateMap<CompanyRegistrationRequest, SponsoringCompanyDto>().ReverseMap();
            CreateMap<PaymentPointRegistrationRequest, PaymentPoint>().ReverseMap();
            CreateMap<PaymentPointRegistrationRequest, PaymentPointDto>().ReverseMap();
            CreateMap<CreatePaymentPointDto, PaymentPointRegistrationRequest>().ReverseMap();
        }
    }
}
