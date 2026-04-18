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
        public Trip Trip { get; set; }
        public int SupervisorId { get; private set; }
        [ForeignKey("SupervisorId")]
        public User Supervisor { get; set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
        public SupervisorMission(
              string? notes,
              bool status,
              string? reasonForReject,
              int tripId,
              int supervisorId,
              int adminId)
        {
            if (tripId <= 0)
                throw new NegativeException("Trip Id");

            if (supervisorId <= 0)
                throw new NegativeException("Supervisor Id");

            if (adminId <= 0)
                throw new NegativeException("Admin Id");

            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject) ? null : reasonForReject.Trim();

            Status = status;

            TripId = tripId;

            SupervisorId = supervisorId;

            AdminId = adminId;
        }
    }
}
