using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public Track(double longitude,double latitude ,double totalDistance,double expectedTime,int startingPointId,
            Area startingPoin,int endingPointId,Area endingPoint)
        {
            
        }
    }
}
