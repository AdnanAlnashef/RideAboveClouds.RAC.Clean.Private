using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public ReportingDecision(string decision,int reportId ,Report report , int adminId,User admin)
        {
            
        }
    }
}
