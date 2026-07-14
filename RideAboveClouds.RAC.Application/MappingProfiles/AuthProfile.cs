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
            CreateMap<PaymentPointRegistrationRequest, PaymentPoint>()
                .ForMember(d => d.ChashPointName, opt => opt.MapFrom(s => s.CashPointName))
                .ReverseMap()
                .ForMember(d => d.CashPointName, opt => opt.MapFrom(s => s.ChashPointName));
            CreateMap<PaymentPointRegistrationRequest, PaymentPointDto>()
                .ForMember(d => d.ChashPointName, opt => opt.MapFrom(s => s.CashPointName))
                .ReverseMap()
                .ForMember(d => d.CashPointName, opt => opt.MapFrom(s => s.ChashPointName));
            CreateMap<CreatePaymentPointDto, PaymentPointRegistrationRequest>()
                .ForMember(d => d.CashPointName, opt => opt.MapFrom(s => s.ChashPointName))
                .ReverseMap()
                .ForMember(d => d.ChashPointName, opt => opt.MapFrom(s => s.CashPointName));
        }
    }
}
