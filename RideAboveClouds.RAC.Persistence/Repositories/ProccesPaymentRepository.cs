using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ProccesPaymentRepository : GenericRepository<ProccesPayment>, IProccesPaymentRepository
    {
        public ProccesPaymentRepository(RACDatabaseContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<ProccesPayment>> GetAllProccesPaymentsWithDetailsAsync()
        {
            var payments = await _context.ProccesPayments.Include(p => p.User).Include(p => p.Shope)
                .Include(p => p.PaymentPoint).ToListAsync();

            return payments;
        }

        public async Task<ProccesPayment> GetProccesPaymentByIdWithDetailsAsync(int id)
        {
            var payment = await _context.ProccesPayments.Include(p => p.User).Include(p => p.Shope)
                .Include(p => p.PaymentPoint).FirstOrDefaultAsync(p => p.Id == id);

            return payment;
        }
    }
}
