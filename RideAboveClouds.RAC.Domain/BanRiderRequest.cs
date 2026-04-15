using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class BanRiderRequest : BaseEntity
    {
        public string Reason { get; private set; }
        public bool Status { get; private set; }
        public string? ReasonForReject { get; private set; }
        public int RiderId { get; private set; }
        [ForeignKey("RiderId")]
        public User Rider { get; private set; }
        public int SupervisorId { get; private set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public BanRiderRequest(string reason ,bool status,string? reasonForReject,int riderId,User rider , int supervisorId
            ,User supervisor,int adminId,User admin)
        {
            
        }
    }
}
