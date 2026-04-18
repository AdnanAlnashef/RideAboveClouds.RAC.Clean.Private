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
        public User Reporting { get; set; }
        public int ReportedId { get; private set; }
        [ForeignKey("ReportedId")]
        public User Reported { get; set; }
        public Report(
                string text,
                ReportType reportType,
                bool status,
                int reportingId,
                int reportedId)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new RequiredException("Text.");

            if (reportingId <= 0)
                throw new NegativeException("Reporting Id");

            if (reportedId <= 0)
                throw new NegativeException("Reported Id");

            if (reportingId == reportedId)
                throw new DomainException("User cannot report himself.");

            Text = text.Trim();
            ReportType = reportType;
            Status = status;

            ReportingId = reportingId;

            ReportedId = reportedId;
        }
    }
}
