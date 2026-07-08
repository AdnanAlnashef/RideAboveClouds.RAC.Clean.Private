using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;
using RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ReportingDecisionValidations;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ReportingDecisionService : IReportingDecisionService
    {
        private readonly IReportingDecisionRepository _reportingDecisionRepository;
        private readonly IReportRepository _reportRepository;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public ReportingDecisionService(IReportingDecisionRepository reportingDecisionRepository, IReportRepository reportRepository,
            INotificationService notificationService, IMapper mapper)
        {
            _reportingDecisionRepository = reportingDecisionRepository;
            _reportRepository = reportRepository;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<int> AddReportingDecisionAsync(CreateReportingDecisionDto reportingDecisionDto)
        {
            var validator = new CreateReportingDecisionDtoValidator();
            var validationResult = await validator.ValidateAsync(reportingDecisionDto);
            
            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var reportingDecision = _mapper.Map<ReportingDecision>(reportingDecisionDto);
            var id = await _reportingDecisionRepository.CreateAsync(reportingDecision);

            var report = await _reportRepository.GetByIdAsync(reportingDecisionDto.ReportId);
            if (report != null)
            {
                report.Status = true;
                await _reportRepository.UpdateAsync(report);
            }

            await SendNotificationsAsync(reportingDecisionDto.ReportId, reportingDecisionDto.Decision);

            return id;
        }

        public async Task DeleteReportingDecisionAsync(int id)
        {
            var reportingDecision = await _reportingDecisionRepository.GetByIdAsync(id);
            if (reportingDecision == null)
            {
                throw new NotFoundException(nameof(ReportingDecision), id);
            }
            await _reportingDecisionRepository.DeleteAsync(reportingDecision);
        }

        public async Task<List<ReportingDecisionDto>> GetAllReportingDecisionsAsync()
        {
            var reportingDecisions = await _reportingDecisionRepository.GetAllReportingDecisionsWithDetailsAsync();
            return _mapper.Map<List<ReportingDecisionDto>>(reportingDecisions);
        }

        public async Task<ReportingDecisionDto> GetReportingDecisionByIdAsync(int id)
        {
            var reportingDecision = await _reportingDecisionRepository.GetReportingDecisionWithDetailsAsync(id);
            if (reportingDecision == null)
            {
                throw new NotFoundException(nameof(ReportingDecision), id);
            }
            return _mapper.Map<ReportingDecisionDto>(reportingDecision);
        }

        public async Task UpdateReportingDecisionAsync(UpdateReportingDecisionDto reportingDecisionDto)
        {
            var validator = new UpdateReportingDecisionDtoValidator();
            var validationResult = await validator.ValidateAsync(reportingDecisionDto);
            
            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var reportingDecision = await _reportingDecisionRepository.GetByIdAsync(reportingDecisionDto.Id);
            if (reportingDecision == null)
            {
                throw new NotFoundException(nameof(ReportingDecision), reportingDecisionDto.Id);
            }

            _mapper.Map(reportingDecisionDto, reportingDecision);
            await _reportingDecisionRepository.UpdateAsync(reportingDecision);

            await SendNotificationsAsync(reportingDecisionDto.ReportId, reportingDecisionDto.Decision);
        }

        private async Task SendNotificationsAsync(int reportId, string decision)
        {
            var report = await _reportRepository.GetByIdAsync(reportId);
            if (report != null)
            {
                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    UserId = report.ReportingId,
                    NotificationType = NotificationType.ReportDecision,
                    Text = $"Your report decision has been updated. Result: {decision}"
                });

                await _notificationService.AddNotificationAsync(new CreateNotificationDto
                {
                    UserId = report.ReportedId,
                    NotificationType = NotificationType.ReportDecision,
                    Text = $"A report against you has been updated with a decision. Result: {decision}"
                });
            }
        }
    }
}
