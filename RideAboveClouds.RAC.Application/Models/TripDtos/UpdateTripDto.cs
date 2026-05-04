using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.Models.TripDtos
{
    public class UpdateTripDto
    {
        public int Id { get; set; }
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public DateTime DateTime { get; set; }
        public bool Status { get; set; }
        public string TripType { get; set; }
        public int TrackId { get; set; }
    }

}
