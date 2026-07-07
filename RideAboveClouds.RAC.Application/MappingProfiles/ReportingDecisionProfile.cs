using AutoMapper;
using RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.MappingProfiles
{
    public class ReportingDecisionProfile : Profile
    {
        public ReportingDecisionProfile()
        {
            CreateMap<ReportingDecision, ReportingDecisionDto>().ReverseMap();
            CreateMap<ReportingDecision, CreateReportingDecisionDto>().ReverseMap();
            CreateMap<ReportingDecision, UpdateReportingDecisionDto>().ReverseMap();
        }
    }
}
