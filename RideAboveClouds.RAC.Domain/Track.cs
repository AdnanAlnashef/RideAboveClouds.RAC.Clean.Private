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
                throw new NegativeException("Total ");

            if (expectedTime <= 0)
                throw new NegativeException("Expected");

            if (startingPointId <= 0)
                throw new NegativeException("Starting Point Id ");

            if (startingPoint is null)
                throw new NullException("Starting Point");

            if (startingPoint.Id != startingPointId)
                throw new NotMatchException("Starting Point Id","");

            if (endingPointId <= 0)
                throw new NegativeException("Ending Point Id");

            if (endingPoint is null)
                throw new NullException("Ending Point");

            if (endingPoint.Id != endingPointId)
                throw new NotMatchException("Ending Point Id","");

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
