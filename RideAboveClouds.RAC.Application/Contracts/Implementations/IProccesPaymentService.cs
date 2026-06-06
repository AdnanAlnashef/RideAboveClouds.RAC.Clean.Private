using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IProccesPaymentService
    {
        Task<List<ProccesPaymentDto>> GetAllProccessPaymentsAsync();
        Task<ProccesPaymentDto> GetProccesPaymentByIdAsync(int procId);
        Task<int> AddProccesPaymentAsync(CreateProccesPaymentDto procDto);
    }
}
