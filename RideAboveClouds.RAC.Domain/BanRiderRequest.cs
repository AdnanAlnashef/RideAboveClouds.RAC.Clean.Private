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
        public User Rider { get; private set; }
        public int SupervisorId { get; private set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public BanRiderRequest(
       string reason,
       bool status,
       string? reasonForReject,
       int riderId,
       User rider,
       int supervisorId,
       User supervisor,
       int adminId,
       User admin)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainException("Reason cannot be empty.");

            if (rider is null)
                throw new DomainException("Rider cannot be null.");

            if (supervisor is null)
                throw new DomainException("Supervisor cannot be null.");

            if (admin is null)
                throw new DomainException("Admin cannot be null.");

            if (riderId <= 0)
                throw new DomainException("RiderId must be greater than 0.");

            if (supervisorId <= 0)
                throw new DomainException("SupervisorId must be greater than 0.");

            if (adminId <= 0)
                throw new DomainException("AdminId must be greater than 0.");

            if (rider.Id != riderId)
                throw new DomainException("RiderId does not match Rider entity.");

            if (supervisor.Id != supervisorId)
                throw new DomainException("SupervisorId does not match Supervisor entity.");

            if (admin.Id != adminId)
                throw new DomainException("AdminId does not match Admin entity.");

            // تثبيت القيم (Assignment النهائي)
            Reason = reason.Trim();
            Status = status;
            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject)
                ? null
                : reasonForReject.Trim();

            RiderId = riderId;
            SupervisorId = supervisorId;
            AdminId = adminId;

            Rider = rider;
            Supervisor = supervisor;
            Admin = admin;
        }
    }
}
