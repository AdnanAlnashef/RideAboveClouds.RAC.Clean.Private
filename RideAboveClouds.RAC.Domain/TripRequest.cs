using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public TripRequest(bool status,string? reasonForReject,int adminId,User admin ,int TripId,Trip trip)
        {
            
        }
    }
}
