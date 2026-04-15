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
        public string Name { get; private set; }
        public int GovernorateId { get; private set; }
        [ForeignKey("GovernorateId")]
        public Governorate Governorate { get; private set; }
        public Area(string name,int governorateId,Governorate governorate)
        {
            
        }
    }
}
