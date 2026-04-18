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
                throw new DomainException("Decision cannot be empty.");

            if (reportId <= 0)
                throw new DomainException("ReportId must be greater than 0.");

            if (report is null)
                throw new DomainException("Report cannot be null.");

            if (adminId <= 0)
                throw new DomainException("AdminId must be greater than 0.");

            if (admin is null)
                throw new DomainException("Admin cannot be null.");

            if (report.Id != reportId)
                throw new DomainException("ReportId does not match Report entity.");

            Decision = decision.Trim();

            ReportId = reportId;
            Report = report;

            AdminId = adminId;
            Admin = admin;
        }
    }
}
