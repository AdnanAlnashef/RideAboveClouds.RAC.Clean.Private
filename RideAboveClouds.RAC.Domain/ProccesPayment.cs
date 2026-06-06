using System.ComponentModel.DataAnnotations.Schema;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Domain
{
    public class ProccesPayment : BaseEntity
    {
        public double PaidValue { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public bool Status { get; set; }
        public PaymentType PaymentType { get; set; }
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
        public int RefrencesId { get; set; }
        public int? ShopeId { get; set; }
        [ForeignKey("ShopeId")]
        public Shope? Shope { get; set; }
        public int? PaymentPointId { get; set; }
        [ForeignKey("PaymentPointId")]
        public PaymentPoint PaymentPoint { get; set; }
        public Guid? CashPointConfirmationCode { get; set; }
        public string? BankTransactionId { get; set; }
    }
}
