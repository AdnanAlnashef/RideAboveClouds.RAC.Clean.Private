using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;

namespace RideAboveClouds.RAC.Application.DTOs.TripDtos
{
    public class TripDto
    {
        public int Id { get; set; }
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public DateTime DateTime { get; set; }
        public bool Status { get; set; }
        public string TripType { get; set; }
        public Guid ConfirmationCode { get; set; }
        public int OriginatorId { get; set; }
        public int TrackId { get; set; }
        public TrackDto Track { get; set; }
    }
}
