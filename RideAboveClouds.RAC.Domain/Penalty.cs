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
        public User User { get; private set; }
        public Penalty(PenaltyType penaltyType, bool status, int userId, User user)
        {
            if (userId <= 0)
                throw new DomainException("UserId must be greater than 0.");

            if (user is null)
                throw new DomainException("User cannot be null.");

            if (user.Id != userId)
                throw new DomainException("UserId does not match User entity.");

            PenaltyType = penaltyType;
            Status = status;

            UserId = userId;
            User = user;
        }
    }
}
