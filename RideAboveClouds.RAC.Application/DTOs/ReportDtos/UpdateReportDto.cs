using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.ReportDtos
{
    public class UpdateReportDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public ReportType ReportType { get; set; }
        public bool Status { get; set; }
        public int ReportingId { get; set; }
        public int ReportedId { get; set; }
    }
}
