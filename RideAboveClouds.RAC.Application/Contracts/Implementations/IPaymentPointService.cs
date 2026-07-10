using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IPaymentPointService
    {
        Task<List<PaymentPointDto>> GetAllPaymentPointsAsync();
        Task<PaymentPointDto> GetPaymentPointByIdAsync(int pointId);
        Task<int> CreatePaymentPointAsync(CreatePaymentPointDto paymentPoint);
        Task UdpdatePaymentPointAsync(UpdatePaymentPointDto paymentPoint);
        Task DeletePaymentPointAsync(int pointId);
        Task ChangeIsActivePointAsync(int pointId, bool isActive);
        Task<PaymentPointDto> GetPaymentPointByUserIdAsync(int userId);
        Task<List<PaymentPointDto>> GetAllPaymentPointsByGovernorateAsync(int governorateId);
        Task<List<PaymentPointDto>> GetAllActivePaymentPointsByGovernorateAsync(int governorateId);
    }
}
