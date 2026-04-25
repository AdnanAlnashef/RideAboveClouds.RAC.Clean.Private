using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class Area : BaseEntity
    {
        public string Name { get; set; }
        public int GovernorateId { get; set; }
        [ForeignKey("GovernorateId")]
        public Governorate Governorate { get; set; }

        public Area(int id, string name, int governorateId)
        {
            Id = id;
            Name = name;
            GovernorateId = governorateId;
        }

        public Area() { }
    }
}
