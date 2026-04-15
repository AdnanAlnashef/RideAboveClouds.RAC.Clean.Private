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
    public class Trip : BaseEntity
    {
        public int RangeRiders { get; private set; }
        public double Cost { get; private set; }
        public DateTime DateTime { get; private set; }
        public bool Status { get; private set; }
        public TripType TripType { get; private set; }
        public Guid ConfirmationCode { get; private set; }
        public int OrginatorId { get; private set; }
        [ForeignKey("OrginatorId")]
        public User User { get; private set; }
        public int TrackId { get; private set; }
        [ForeignKey("TrackId")]
        public Track Track { get; private set; }
        public Trip(int rangeRiders,double cost,DateTime dateTime,bool status, TripType tripType,Guid confirmationCode,
            int OrginatorId,User user,int TrackId,Track track)
        {
            
        }
    }
}
