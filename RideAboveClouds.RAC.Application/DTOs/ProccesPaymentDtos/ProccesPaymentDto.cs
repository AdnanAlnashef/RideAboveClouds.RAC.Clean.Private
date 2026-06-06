using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos
{
    public class ProccesPaymentDto
    {
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public double PaidValue { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public bool Status { get; set; }
        public PaymentType PaymentType { get; set; }
        public int? UserId { get; set; }
        public int RefrencesId { get; set; }
        public int? PaymentPointId { get; set; }
        public int? ShopeId { get; set; }
        public Guid? CashPointConfirmationCode { get; set; }
        public string? BankTransactionId { get; set; }
        public ShopeDto Shope { get; set; }
        public PaymentPointDto PaymentPoint { get; set; }
        public UserDto User { get; set; }
    }
}
