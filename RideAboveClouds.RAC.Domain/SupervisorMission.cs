using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class SupervisorMission : BaseEntity
    {
        public string? Notes { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
        public int SupervisorId { get; set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; set; }
        public int AdminId { get; set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
    }
}
