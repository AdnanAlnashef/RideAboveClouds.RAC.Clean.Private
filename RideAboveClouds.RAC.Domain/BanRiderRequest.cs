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
    public class BanRiderRequest : BaseEntity
    {
        public string Reason { get; private set; }
        public bool Status { get; private set; }
        public string? ReasonForReject { get; private set; }
        public int RiderId { get; private set; }
        [ForeignKey("RiderId")]
        public User Rider { get; set; }
        public int SupervisorId { get; private set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
        public BanRiderRequest(
               string reason,
               bool status,
               string? reasonForReject,
               int riderId,
               int supervisorId,
               int adminId)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new RequiredException("Reason");

            if (riderId <= 0)
                throw new NegativeException("Rider Id");

            if (supervisorId <= 0)
                throw new NegativeException("Supervisor Id");

            if (adminId <= 0)
                throw new NegativeException("Admin Id ");

           
            Reason = reason.Trim();
            Status = status;
            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject)
                ? null
                : reasonForReject.Trim();

            RiderId = riderId;
            SupervisorId = supervisorId;
            AdminId = adminId;
        }
    }
}
