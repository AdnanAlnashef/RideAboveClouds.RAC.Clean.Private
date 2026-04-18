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
