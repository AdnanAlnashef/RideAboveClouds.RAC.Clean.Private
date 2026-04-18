using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class Track : BaseEntity
    {
        public double Longitude { get; private set; }
        public double Latitude { get; private set; }
        public double TotalDistance { get; private set; }
        public double ExpectedTime { get; private set; }
        public int StartingPointId { get; private set; }
        [ForeignKey("StartingPointId")]
        public Area StartingPoint { get; private set; }
        public int EndingPointId { get; private set; }
        [ForeignKey("EndingPointId")]
        public Area EndingPoint { get; private set; }
        public Track(
            double longitude,
            double latitude,
            double totalDistance,
            double expectedTime,
            int startingPointId,
            Area startingPoint,
            int endingPointId,
            Area endingPoint)
        {
            if (totalDistance <= 0)
                throw new DomainException("Total distance must be greater than 0.");

            if (expectedTime <= 0)
                throw new DomainException("Expected time must be greater than 0.");

            if (startingPointId <= 0)
                throw new DomainException("StartingPointId must be greater than 0.");

            if (startingPoint is null)
                throw new DomainException("StartingPoint cannot be null.");

            if (startingPoint.Id != startingPointId)
                throw new DomainException("StartingPointId does not match entity.");

            if (endingPointId <= 0)
                throw new DomainException("EndingPointId must be greater than 0.");

            if (endingPoint is null)
                throw new DomainException("EndingPoint cannot be null.");

            if (endingPoint.Id != endingPointId)
                throw new DomainException("EndingPointId does not match entity.");

            Longitude = longitude;
            Latitude = latitude;

            TotalDistance = totalDistance;
            ExpectedTime = expectedTime;

            StartingPointId = startingPointId;
            StartingPoint = startingPoint;

            EndingPointId = endingPointId;
            EndingPoint = endingPoint;
        }
    }
}
