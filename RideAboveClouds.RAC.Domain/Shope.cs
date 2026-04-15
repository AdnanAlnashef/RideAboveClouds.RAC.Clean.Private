using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class Shope : BaseEntity
    {
        public string Name { get; private set; }
        public double Longitude { get; private set; }
        public double Latitude { get; private set; }
        public string PhoneNumber { get; private set; }
        public string? LinksSocialMedia { get; private set; }
        public string? LogoUrl { get; private set; }
        public string? ShopePhoto { get; private set; }
        public int AreaId { get; private set; }
        [ForeignKey("AreaId")]
        public Area Area { get; private set; }
        public Shope(string name,double logitude,double latitude ,string phoneNamber,string?linksSocialMadia,
            string? logoUrl,string?shopePhoto, int areaId,Area area)
        {
            
        }

    }
}
