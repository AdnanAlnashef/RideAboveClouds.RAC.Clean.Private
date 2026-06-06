using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos
{
    public class CreateProccesPaymentDto
    {
        public double PaidValue { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentType PaymentType { get; set; }
        public int? UserId { get; set; }
        public int?ShopeId { get; set; }
        public int RefrencesId { get; set; }
        public int? PaymentPointId { get; set; }
        public Guid? CashPointConfirmationCode { get; set; }
        public string? BankTransactionId { get; set; }
    }
}
