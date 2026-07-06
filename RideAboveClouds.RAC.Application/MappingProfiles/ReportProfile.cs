using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ReportDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ReportProfile : Profile
    {
        public ReportProfile()
        {
            CreateMap<ReportDto, Report>().ReverseMap();
            CreateMap<Report, CreateReportDto>().ReverseMap();
            CreateMap<Report, UpdateReportDto>().ReverseMap();
        }
    }
}
