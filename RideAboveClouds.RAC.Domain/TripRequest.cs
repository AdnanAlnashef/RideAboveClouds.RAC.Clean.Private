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
    public class TripRequest : BaseEntity
    {
        public bool Status { get; private set; }
        public string? ReasonForReject { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; private set; }
        public TripRequest(
            bool status,
            string? reasonForReject,
            int adminId,
            User admin,
            int tripId,
            Trip trip)
        {
            if (adminId <= 0)
                throw new DomainException("AdminId must be greater than 0.");

            if (admin is null)
                throw new DomainException("Admin cannot be null.");

            if (admin.Id != adminId)
                throw new DomainException("AdminId does not match User entity.");

            if (tripId <= 0)
                throw new DomainException("TripId must be greater than 0.");

            if (trip is null)
                throw new DomainException("Trip cannot be null.");

            if (trip.Id != tripId)
                throw new DomainException("TripId does not match Trip entity.");

            Status = status;

            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject)
                ? null
                : reasonForReject.Trim();

            AdminId = adminId;
            Admin = admin;

            TripId = tripId;
            Trip = trip;
        }
    }
}
