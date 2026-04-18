using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class User : BaseEntity
    {
        public int ExperianceYears { get; private set; }
        public string ApplicationUserId { get; private set; }
        public User(int experianceYears, string applicationUserId)
        {
            if (experianceYears < 0)
                throw new DomainException("Experience years cannot be negative.");

            if (string.IsNullOrWhiteSpace(applicationUserId))
                throw new DomainException("ApplicationUserId cannot be empty.");

            ExperianceYears = experianceYears;
            ApplicationUserId = applicationUserId.Trim();
        }

    }
}
