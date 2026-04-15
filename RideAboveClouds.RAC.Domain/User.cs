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
        public int ExperianceYears { get; private set; }
        public string ApplicationUserId { get; private set; }
        public User(int experianceYears,string applicationUserId)
        {
            
        }
    }
}
