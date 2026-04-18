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
                throw new NegativeException("Admin Id");

            if (admin is null)
                throw new NullException("Admin");

            if (admin.Id != adminId)
                throw new NotMatchException("Admin Id","");

            if (tripId <= 0)
                throw new NegativeException("Trip Id");

            if (trip is null)
                throw new NullException("Trip");

            if (trip.Id != tripId)
                throw new NotMatchException("Trip Id","Trip ");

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
