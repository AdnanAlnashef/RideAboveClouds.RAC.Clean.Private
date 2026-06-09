using System.ComponentModel.DataAnnotations.Schema;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class ReportingDecision : BaseEntity
    {
        public string Decision { get; set; }
        public int ReportId { get; set; }
        [ForeignKey("ReportId")]
        public Report Report { get; set; }
        public int AdminId { get; set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
    }
}
