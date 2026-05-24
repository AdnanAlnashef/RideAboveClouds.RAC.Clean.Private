using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.DTOs.TrackDtos
{
    public class TrackDto
    {
        public int Id { get; set; }
        public double StartingAreaLongitude { get; set; }
        public double StartingAreaLatitude { get; set; }
        public double EndingAreaLongitude { get; set; }
        public double EndingAreaLatitude { get; set; }
        public double TotalDistance { get; set; }
        public double ExpectedTime { get; set; }
        public int StartingPointId { get; set; }
        public AreaDto? StartingPoint { get; set; }
        public int EndingPointId { get; set; }
        public AreaDto? EndingPoint { get; set; }
    }
}
