using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class User : BaseEntity
    {
        public int ExperianceYears { get; set; }
        public string ApplicationUserId { get; set; }

        public User(int id, int experianceYears, string applicationUserId)
        {
            Id = id;
            ExperianceYears = experianceYears;
            ApplicationUserId = applicationUserId;
        }

        public User() { }
    }
}
