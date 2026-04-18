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
                throw new DomainException("Range riders must be greater than 0.");

            if (cost <= 0)
                throw new DomainException("Cost must be greater than 0.");

            if (dateTime == default)
                throw new DomainException("Invalid date and time.");

            if (confirmationCode == Guid.Empty)
                throw new DomainException("Confirmation code cannot be empty.");

            if (originatorId <= 0)
                throw new DomainException("OriginatorId must be greater than 0.");

            if (user is null)
                throw new DomainException("User cannot be null.");

            if (user.Id != originatorId)
                throw new DomainException("OriginatorId does not match User entity.");

            if (trackId <= 0)
                throw new DomainException("TrackId must be greater than 0.");

            if (track is null)
                throw new DomainException("Track cannot be null.");

            if (track.Id != trackId)
                throw new DomainException("TrackId does not match Track entity.");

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
