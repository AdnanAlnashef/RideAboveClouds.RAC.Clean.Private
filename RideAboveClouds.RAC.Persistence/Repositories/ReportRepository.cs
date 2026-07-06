using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ReportRepository : GenericRepository<Report>, IReportRepository
    {
        public ReportRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {
        }

        public async Task<List<Report>> GetAllReportsWithDetailsAsync()
        {
            var reports = await _context.Reports
                .Include(x => x.Reporting)
                .Include(x => x.Reported)
                .ToListAsync();

            return reports;
        }

        public async Task<Report> GetReportWithDetailsAsync(int id)
        {
            var report = await _context.Reports
                .Include(x => x.Reporting)
                .Include(x => x.Reported)
                .FirstOrDefaultAsync(x => x.Id == id);

            return report;
        }
    }
}
