using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class Penalty : BaseEntity
    {
        public PenaltyType PenaltyType { get; private set; }
        public bool Status { get; private set; }
        public int UserId { get; private set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public Penalty(PenaltyType penaltyType, bool status, int userId)
        {
            if (userId <= 0)
                throw new NegativeException("User Id");

            PenaltyType = penaltyType;
            Status = status;

            UserId = userId;
        }
    }
}
