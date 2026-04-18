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
        public SupervisorMission(
      string? notes,
      bool status,
      string? reasonForReject,
      int tripId,
      Trip trip,
      int supervisorId,
      User supervisor,
      int adminId,
      User admin)
        {
            if (tripId <= 0)
                throw new DomainException("TripId must be greater than 0.");

            if (trip is null)
                throw new DomainException("Trip cannot be null.");

            if (trip.Id != tripId)
                throw new DomainException("TripId does not match Trip entity.");

            if (supervisorId <= 0)
                throw new DomainException("SupervisorId must be greater than 0.");

            if (supervisor is null)
                throw new DomainException("Supervisor cannot be null.");

            if (supervisor.Id != supervisorId)
                throw new DomainException("SupervisorId does not match Supervisor entity.");

            if (adminId <= 0)
                throw new DomainException("AdminId must be greater than 0.");

            if (admin is null)
                throw new DomainException("Admin cannot be null.");

            if (admin.Id != adminId)
                throw new DomainException("AdminId does not match Admin entity.");

            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject) ? null : reasonForReject.Trim();

            Status = status;

            TripId = tripId;
            Trip = trip;

            SupervisorId = supervisorId;
            Supervisor = supervisor;

            AdminId = adminId;
            Admin = admin;
        }
    }
}
