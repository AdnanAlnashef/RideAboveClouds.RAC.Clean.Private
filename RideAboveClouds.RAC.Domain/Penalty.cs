using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Domain
{
    public class Penalty : BaseEntity
    {
        public PenaltyType PenaltyType { get; private set; }
        public bool Status { get; private set; }
        public int UserId { get; private set; }
        [ForeignKey("UserId")]
        public User User { get; private set; }
        public Penalty(PenaltyType penaltyType,bool status,int userId,User user)
        {
            
        }
    }
}
