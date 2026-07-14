using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class PaymentPointProfile : Profile
    {
        public PaymentPointProfile()
        {
            CreateMap<PaymentPoint, PaymentPointDto>().ReverseMap();
            CreateMap<PaymentPoint, CreatePaymentPointDto>().ReverseMap();
            CreateMap<PaymentPoint, UpdatePaymentPointDto>().ReverseMap();
            CreateMap<PaymentPointRegistrationRequest, CreatePaymentPointDto>()
                .ForMember(d => d.ChashPointName, opt => opt.MapFrom(s => s.CashPointName))
                .ReverseMap()
                .ForMember(d => d.CashPointName, opt => opt.MapFrom(s => s.ChashPointName));
            CreateMap<PaymentPointDto, User>().ReverseMap();
            CreateMap<PaymentPointDto, UserDto>().ReverseMap();
            CreateMap<UpdatePaymentPointDto, User>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId))
                .ReverseMap();
        }
    }
}
