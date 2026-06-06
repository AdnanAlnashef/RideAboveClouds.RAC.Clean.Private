
namespace RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos
{
    public class CreatePaymentsInPaymentPointDto
    {
        public int UserId { get; set; }
        public int PaymentPointId { get; set; }
        public Guid ConfirmationCode { get; set; }
    }
}
