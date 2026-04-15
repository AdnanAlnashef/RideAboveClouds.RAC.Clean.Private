using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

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
        public SponsorshipRequest(SponsorshipLevel sponsorshipLevel,double cost ,double status,string? reasonForReject
            ,int sponsoringCompanyId,SponsoringCompany sponsoringCompany,int tripId ,Trip trip,int adminId,User Admin)
        {
            
        }
    }
}
