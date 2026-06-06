using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IPaymentPointRepository : IGenericRepository<PaymentPoint>
    {
        Task<List<PaymentPoint>> GetAllPaymentPointsWithDetailsAsync();
        Task<PaymentPoint> GetPaymentPointWithDetailsByIdAsync(int id);
        Task<PaymentPoint> GetPaymentPointWithDetailsByUserIdAsync(int userId);
    }
}
