using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.ReportDtos
{
    public class ReportDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public ReportType ReportType { get; set; }
        public bool Status { get; set; }
        public int ReportingId { get; set; }
        public UserDto Reporting { get; set; }
        public int ReportedId { get; set; }
        public UserDto Reported { get; set; }
    }
}
