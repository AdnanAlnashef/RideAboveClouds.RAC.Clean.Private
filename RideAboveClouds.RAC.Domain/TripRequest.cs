using System.ComponentModel.DataAnnotations.Schema;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class TripRequest : BaseEntity
    {
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int AdminId { get; set; }
        [ForeignKey("AdminId")]
        public User Admin { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
    }
}
