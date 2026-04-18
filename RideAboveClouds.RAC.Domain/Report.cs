using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class Report : BaseEntity
    {
        public string Text { get; private set; }
        public ReportType ReportType { get; private set; }
        public bool Status { get; private set; }
        public int ReportingId { get; private set; }
        [ForeignKey("ReportingId")]
        public User Reporting { get; private set; }
        public int ReportedId { get; private set; }
        [ForeignKey("ReportedId")]
        public User Reported { get; private set; }
        public Report(
    string text,
    ReportType reportType,
    bool status,
    int reportingId,
    User reporting,
    int reportedId,
    User reported)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new DomainException("Report text cannot be empty.");

            if (reportingId <= 0)
                throw new DomainException("ReportingId must be greater than 0.");

            if (reportedId <= 0)
                throw new DomainException("ReportedId must be greater than 0.");

            if (reporting is null)
                throw new DomainException("Reporting user cannot be null.");

            if (reported is null)
                throw new DomainException("Reported user cannot be null.");

            if (reporting.Id != reportingId)
                throw new DomainException("ReportingId does not match Reporting user.");

            if (reported.Id != reportedId)
                throw new DomainException("ReportedId does not match Reported user.");

            if (reportingId == reportedId)
                throw new DomainException("User cannot report himself.");

            Text = text.Trim();
            ReportType = reportType;
            Status = status;

            ReportingId = reportingId;
            Reporting = reporting;

            ReportedId = reportedId;
            Reported = reported;
        }
    }
}
