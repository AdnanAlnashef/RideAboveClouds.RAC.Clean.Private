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
    public class ProccesPayment : BaseEntity
    {
        public double PaidValue { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public bool Status { get; private set; }
        public PaymentType PaymentType { get; private set; }
        public int UserId { get; private set; }
        [ForeignKey("UserId")]
        public User User { get; private set; }
        public int RefrencesId { get; private set; }
        public int? PaymentPointId { get; private set; }
        [ForeignKey("PaymentPointId")]
        public PaymentPoint PaymentPoint { get; private set; }
        public Guid? CashPointConfirmationCode { get; private set; }
        public string? BankTransactionId { get; private set; }
        public ProccesPayment(
            double paidValue,
            PaymentMethod paymentMethod,
            bool status,
            PaymentType paymentType,
            int userId,
            User user,
            int refrencesId,
            int? paymentPointId,
            PaymentPoint paymentPoint,
            Guid? cashPointConfirmationCode,
            string? bankTransactionId)
        {
            if (paidValue <= 0)
                throw new NegativeException("Paid ");

            if (userId <= 0)
                throw new NegativeException("User Id ");

            if (user is null)
                throw new NullException("User");

            if (user.Id != userId)
                throw new NotMatchException("User Id","User");

            if (refrencesId <= 0)
                throw new NegativeException("References Id");

         
            if (paymentPointId.HasValue)
            {
                if (paymentPoint is null)
                    throw new NullException("Payment Point");

                if (paymentPoint.Id != paymentPointId.Value)
                    throw new NotMatchException("Payment Point Id","");
            }

           
            if (  string.IsNullOrWhiteSpace(bankTransactionId))
            {
                throw new NullException("Bank Transaction Id ");
            }

          
            if ( cashPointConfirmationCode == null)
            {
                throw new NullException("Cash Point Confirmation Code ");
            }

            PaidValue = paidValue;
            PaymentMethod = paymentMethod;
            Status = status;
            PaymentType = paymentType;

            UserId = userId;
            User = user;

            RefrencesId = refrencesId;

            PaymentPointId = paymentPointId;
            PaymentPoint = paymentPoint;

            CashPointConfirmationCode = cashPointConfirmationCode;
            BankTransactionId = bankTransactionId;
        }
    }
}
