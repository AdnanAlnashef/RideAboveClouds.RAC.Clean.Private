using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class Governorate : BaseEntity
    {
        public string Name { get; private set; }
        public Governorate(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("name cannot be empty.");

            Name = name; 
        }
    }
}
