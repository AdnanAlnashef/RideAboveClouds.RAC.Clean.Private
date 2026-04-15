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
        public string? Notes { get; private set; }
        public bool Status { get; private set; }
        public string? ReasonForReject { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; private set; }
        public int SupervisorId { get; private set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public SupervisorMission(string? notes,bool status ,string? reasonForReject,int tripId,Trip trip,
            int supervisorId,User supervisor ,int AdminId ,User Admin)
        {
            
        }
    }
}
