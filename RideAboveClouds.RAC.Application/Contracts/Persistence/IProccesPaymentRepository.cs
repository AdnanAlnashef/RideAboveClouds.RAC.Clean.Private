using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IProccesPaymentRepository : IGenericRepository<ProccesPayment>
    {
        Task<List<ProccesPayment>> GetAllProccesPaymentsWithDetailsAsync();
        Task<ProccesPayment> GetProccesPaymentByIdWithDetailsAsync(int id);
    }
}
