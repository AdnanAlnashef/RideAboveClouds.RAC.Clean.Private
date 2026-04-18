using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class ReportingDecision : BaseEntity
    {
        public string Decision { get; private set; }
        public int ReportId { get; private set; }
        [ForeignKey("ReportId")]
        public Report Report { get; set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
        public ReportingDecision(
            string decision,
            int reportId,
            int adminId)
        {
            if (string.IsNullOrWhiteSpace(decision))
                throw new RequiredException("Decision.");

            if (reportId <= 0)
                throw new NegativeException("Report Id");

            if (adminId <= 0)
                throw new NegativeException("Admin Id");

            Decision = decision.Trim();

            ReportId = reportId;

            AdminId = adminId;
        }
    }
}
