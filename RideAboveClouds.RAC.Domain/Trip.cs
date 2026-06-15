using System.ComponentModel.DataAnnotations.Schema;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Domain
{
    public class Trip : BaseEntity
    {
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public DateTime DateTime { get; set; }
        public bool Status { get; set; }
        public TripType TripType { get; set; }
        public Guid ConfirmationCode { get; set; }
        public int OrginatorId { get; set; }
        [ForeignKey("OrginatorId")]
        public User User { get; set; }
        public int TrackId { get; set; }
        [ForeignKey("TrackId")]
        public Track Track { get; set; }
    }
}
