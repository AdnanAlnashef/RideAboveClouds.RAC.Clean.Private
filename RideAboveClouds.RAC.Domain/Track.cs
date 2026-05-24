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
        public double StartingAreaLongitude { get; set; }
        public double StartingAreaLatitude { get; set; }
        public double EndingAreaLongitude { get; set; }
        public double EndingAreaLatitude { get; set; }
        public double TotalDistance { get; set; }
        public double ExpectedTime { get; set; }
        public int StartingPointId { get; set; }
        [ForeignKey("StartingPointId")]
        public Area StartingPoint { get; set; }
        public int EndingPointId { get; set; }
        [ForeignKey("EndingPointId")]
        public Area EndingPoint { get; set; }
    }
}
