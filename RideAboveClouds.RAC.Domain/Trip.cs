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
        public Trip(
     int rangeRiders,
     double cost,
     DateTime dateTime,
     bool status,
     TripType tripType,
     Guid confirmationCode,
     int originatorId,
     User user,
     int trackId,
     Track track)
        {
            if (rangeRiders <= 0)
                throw new NegativeException("Range");

            if (cost <= 0)
                throw new NegativeException("Cost");

            if (dateTime == default)
                throw new DomainException("Invalid date and time.");

            if (confirmationCode == Guid.Empty)
                throw new DomainException("Confirmation code cannot be empty.");

            if (originatorId <= 0)
                throw new NegativeException("Originator Id");

            if (user is null)
                throw new NullException("User");

            if (user.Id != originatorId)
                throw new NotMatchException("Originator Id ","");

            if (trackId <= 0)
                throw new NegativeException("Track Id");

            if (track is null)
                throw new NullException("Track");

            if (track.Id != trackId)
                throw new NotMatchException("Track Id ","");

            RangeRiders = rangeRiders;
            Cost = cost;
            DateTime = dateTime;
            Status = status;
            TripType = tripType;
            ConfirmationCode = confirmationCode;

            OrginatorId = originatorId;
            User = user;

            TrackId = trackId;
            Track = track;
        }
    }
}
