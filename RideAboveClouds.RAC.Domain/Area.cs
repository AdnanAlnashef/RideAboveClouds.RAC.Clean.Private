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
    public class Area : BaseEntity
    {
        public string Name { get; private set; }
        public int GovernorateId { get; private set; }
        [ForeignKey("GovernorateId")]
        public Governorate Governorate { get; set; }
        public Area(string name,int governorateId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new RequiredException("Name");
            if (governorateId == null)
                throw new RequiredException(" Governorate");
            Name = name;
            GovernorateId = governorateId;
            
        }
    }
}
