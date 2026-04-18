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
                throw new NegativeException("Trip Id");

            if (trip is null)
                throw new NullException("Trip");

            if (trip.Id != tripId)
                throw new NotMatchException("Trip Id","Trip");

            if (supervisorId <= 0)
                throw new NegativeException("Supervisor Id");

            if (supervisor is null)
                throw new NullException("Supervisor");

            if (supervisor.Id != supervisorId)
                throw new NotMatchException("Supervisor Id "," Supervisor");

            if (adminId <= 0)
                throw new NegativeException("Admin Id");

            if (admin is null)
                throw new NullException("Admin");

            if (admin.Id != adminId)
                throw new NotMatchException("Admin Id "," Admin");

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
