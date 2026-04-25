using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class Governorate : BaseEntity
    {
        public string Name { get; set; }

        public Governorate(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public Governorate() { }
    }
}
