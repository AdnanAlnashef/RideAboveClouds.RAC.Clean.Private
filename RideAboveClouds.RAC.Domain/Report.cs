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
        public string Text { get; private set; }
        public ReportType ReportType { get; private set; }
        public bool Status { get; private set; }
        public int ReportingId { get; private set; }
        [ForeignKey("ReportingId")]
        public User Reporting { get; private set; }
        public int ReportedId { get; private set; }
        [ForeignKey("ReportedId")]
        public User Reported { get; private set; }
        public Report(string Text,ReportType reportType,bool status,int reportingId,User reporting ,int reprtedId
           , User reported)
        {
            
        }
    }
}
