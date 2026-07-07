using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos
{
    public class CreateReportingDecisionDto
    {
        public string Decision { get; set; }
        public int ReportId { get; set; }
        public int AdminId { get; set; }
    }
}
