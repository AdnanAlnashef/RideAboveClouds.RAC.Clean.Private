using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class SponsorshipRequest : BaseEntity
    {
        public SponsorshipLevel SponsorshipLevel { get; private set; }
        public double Cost { get; private set; }
        public bool Status { get; private set; }
        public string? ReasonForReject { get; private set; }
        public int SponsoringCompanyId { get; private set; }
        [ForeignKey("SponsoringCompanyId")]
        public SponsoringCompany SponsoringCompany { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
        public SponsorshipRequest(
            SponsorshipLevel sponsorshipLevel,
            double cost,
            bool status,
            string? reasonForReject,
            int sponsoringCompanyId,
            int tripId,
            int adminId)
        {
            if (cost <= 0)
                throw new NegativeException("Cost");

            if (sponsoringCompanyId <= 0)
                throw new NegativeException("Sponsoring Company Id ");

            if (tripId <= 0)
                throw new NegativeException("Trip Id");

            if (adminId <= 0)
                throw new NegativeException("Admin Id");

            SponsorshipLevel = sponsorshipLevel;
            Cost = cost;
            Status = status;

            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject)
                ? null
                : reasonForReject.Trim();

            SponsoringCompanyId = sponsoringCompanyId;

            TripId = tripId;

            AdminId = adminId;
        }
    }
}
