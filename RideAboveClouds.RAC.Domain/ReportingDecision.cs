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
        public Report Report { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public ReportingDecision(
    string decision,
    int reportId,
    Report report,
    int adminId,
    User admin)
        {
            if (string.IsNullOrWhiteSpace(decision))
                throw new RequiredException("Decision.");

            if (reportId <= 0)
                throw new NegativeException("Report Id");

            if (report is null)
                throw new NullException("Report.");

            if (adminId <= 0)
                throw new NegativeException("Admin Id");

            if (admin is null)
                throw new NullException("Admin.");

            if (report.Id != reportId)
                throw new NotMatchException("Report Id","Report ");

            Decision = decision.Trim();

            ReportId = reportId;
            Report = report;

            AdminId = adminId;
            Admin = admin;
        }
    }
}
