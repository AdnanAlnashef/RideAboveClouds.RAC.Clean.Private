using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ReportDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ReportValidations;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IMapper _mapper;

        public ReportService(IReportRepository reportRepository, IMapper mapper,
            IUserServiceIdentity userServiceIdentity)
        {
            _reportRepository = reportRepository;
            _userServiceIdentity = userServiceIdentity;
            _mapper = mapper;
        }

        public async Task<int> AddReportAsync(CreateReportDto report)
        {
            var reportValidator = new CreateReportDtoValidator(_reportRepository);
            var validationResult = await reportValidator.ValidateAsync(report);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var reportDomainModel = _mapper.Map<Report>(report);
            reportDomainModel.Status = false;

            return await _reportRepository.CreateAsync(reportDomainModel);
        }

        public async Task DeleteReportAsync(int id)
        {
            var report = await _reportRepository.GetByIdAsync(id);

            if (report is null)
                throw new NotFoundException("This report not found.", id);

            await _reportRepository.DeleteAsync(report);
        }

        public async Task<List<ReportDto>> GetAllReportsAsync()
        {
            var reports = await _reportRepository.GetAllReportsWithDetailsAsync();
            var reportsDto = _mapper.Map<List<ReportDto>>(reports);

            foreach(var report in reportsDto)
            {
                var reportedExp = report.Reported.ExperianceYears;
                var reportingExp = report.Reporting.ExperianceYears;
                report.Reported = await _userServiceIdentity.GetUserByIdAsync(report.Reported.ApplicationUserId);
                report.Reporting = await _userServiceIdentity.GetUserByIdAsync(report.Reporting.ApplicationUserId);
                report.Reported.ExperianceYears = reportedExp;
                report.Reporting.ExperianceYears = reportingExp;
            }

            return reportsDto;
        }

        public async Task<ReportDto> GetReportByIdAsync(int id)
        {
            var report = await _reportRepository.GetReportWithDetailsAsync(id);

            if (report is null)
                throw new NotFoundException("This report not found.", id);

            var reportDto = _mapper.Map<ReportDto>(report);

            var reportedExp = reportDto.Reported.ExperianceYears;
            var reportingExp = reportDto.Reporting.ExperianceYears;
            reportDto.Reported = await _userServiceIdentity.GetUserByIdAsync(reportDto.Reported.ApplicationUserId);
            reportDto.Reporting = await _userServiceIdentity.GetUserByIdAsync(reportDto.Reporting.ApplicationUserId);
            reportDto.Reported.ExperianceYears = reportedExp;
            reportDto.Reporting.ExperianceYears = reportingExp;

            return reportDto;
        }

        public async Task UpdateReportAsync(UpdateReportDto report)
        {
            var reportDomainModel = await _reportRepository.GetByIdAsync(report.Id);

            if (reportDomainModel is null)
                throw new NotFoundException("This report not found.", report.Id);

            var reportValidator = new UpdateReportDtoValidator(_reportRepository);
            var validationResult = await reportValidator.ValidateAsync(report);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            _mapper.Map(report, reportDomainModel);

            await _reportRepository.UpdateAsync(reportDomainModel);
        }
    }
}
