using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class PaymentPointRepository : GenericRepository<PaymentPoint>, IPaymentPointRepository
    {
        public PaymentPointRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<PaymentPoint>> GetAllPaymentPointsWithDetailsAsync()
        {
            var points = await _context.PaymentPoints.Include(x => x.User).ToListAsync();
            return points;
        }

        public async Task<PaymentPoint> GetPaymentPointWithDetailsByIdAsync(int id)
        {
            var point = await _context.PaymentPoints.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == id);

            return point;
        }

        public async Task<PaymentPoint> GetPaymentPointWithDetailsByUserIdAsync(int userId)
        {
            var point = await _context.PaymentPoints.Include(x => x.User).FirstOrDefaultAsync(x => x.UserId == userId);

            return point;
        }
    }
}
