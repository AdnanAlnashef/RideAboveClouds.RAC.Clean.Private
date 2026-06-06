using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ProccesPaymentProfile : Profile
    {
        public ProccesPaymentProfile()
        {
            CreateMap<CreateProccesPaymentDto, ProccesPayment>().ReverseMap();
            CreateMap<ProccesPaymentDto, ProccesPayment>().ReverseMap();
        }
    }
}
