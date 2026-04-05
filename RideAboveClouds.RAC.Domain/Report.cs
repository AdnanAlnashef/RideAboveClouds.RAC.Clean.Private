using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Domain
{
    public class Report : BaseEntity
    {
        public string Text { get; set; }
        public ReportType ReportType { get; set; }
        public bool Status { get; set; }
        public int ReportingId { get; set; }
        [ForeignKey("ReportingId")]
        public User Reporting { get; set; }
        public int ReportedId { get; set; }
        [ForeignKey("ReportedId")]
        public User Reported { get; set; }
    }
}
