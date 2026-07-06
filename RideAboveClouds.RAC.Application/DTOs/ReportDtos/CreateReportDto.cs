using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.ReportDtos
{
    public class CreateReportDto
    {
        public string Text { get; set; }
        public ReportType ReportType { get; set; }
        public int ReportingId { get; set; }
        public int ReportedId { get; set; }
    }
}
