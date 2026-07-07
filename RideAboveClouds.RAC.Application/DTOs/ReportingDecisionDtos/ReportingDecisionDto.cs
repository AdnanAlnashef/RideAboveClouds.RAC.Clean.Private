using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.ReportDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos
{
    public class ReportingDecisionDto
    {
        public int Id { get; set; }
        public string Decision { get; set; }
        public int ReportId { get; set; }
        public ReportDto Report { get; set; }
        public int AdminId { get; set; }
        public UserDto Admin { get; set; }
    }
}
