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
        public SponsorshipLevel SponsorshipLevel { get; set; }
        public double Cost { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int SponsoringCompanyId { get; set; }
        [ForeignKey("SponsoringCompanyId")]
        public SponsoringCompany SponsoringCompany { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
        public int AdminId { get; set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
    }
}
