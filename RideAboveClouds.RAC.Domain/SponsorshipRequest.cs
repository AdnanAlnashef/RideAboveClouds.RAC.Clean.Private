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
        public Trip Trip { get; private set; }
        public int AdminId { get; private set; }
        [ForeignKey("AdminId")]
        public User Admin { get; private set; }
        public SponsorshipRequest(
    SponsorshipLevel sponsorshipLevel,
    double cost,
    bool status,
    string? reasonForReject,
    int sponsoringCompanyId,
    SponsoringCompany sponsoringCompany,
    int tripId,
    Trip trip,
    int adminId,
    User admin)
        {
            if (cost <= 0)
                throw new DomainException("Cost must be greater than 0.");

            if (sponsoringCompanyId <= 0)
                throw new DomainException("SponsoringCompanyId must be greater than 0.");

            if (sponsoringCompany is null)
                throw new DomainException("SponsoringCompany cannot be null.");

            if (sponsoringCompany.Id != sponsoringCompanyId)
                throw new DomainException("SponsoringCompanyId does not match entity.");

            if (tripId <= 0)
                throw new DomainException("TripId must be greater than 0.");

            if (trip is null)
                throw new DomainException("Trip cannot be null.");

            if (trip.Id != tripId)
                throw new DomainException("TripId does not match Trip entity.");

            if (adminId <= 0)
                throw new DomainException("AdminId must be greater than 0.");

            if (admin is null)
                throw new DomainException("Admin cannot be null.");

            SponsorshipLevel = sponsorshipLevel;
            Cost = cost;
            Status = status;

            ReasonForReject = string.IsNullOrWhiteSpace(reasonForReject)
                ? null
                : reasonForReject.Trim();

            SponsoringCompanyId = sponsoringCompanyId;
            SponsoringCompany = sponsoringCompany;

            TripId = tripId;
            Trip = trip;

            AdminId = adminId;
            Admin = admin;
        }
    }
}
