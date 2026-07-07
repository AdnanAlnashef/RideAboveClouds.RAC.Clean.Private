using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ReportingDecisionRepository : GenericRepository<ReportingDecision>, IReportingDecisionRepository
    {
        public ReportingDecisionRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {
        }

        public async Task<List<ReportingDecision>> GetAllReportingDecisionsWithDetailsAsync()
        {
            return await _context.ReportingDecisions
                .Include(rd => rd.Report)
                .Include(rd => rd.Admin)
                .ToListAsync();
        }

        public async Task<ReportingDecision> GetReportingDecisionWithDetailsAsync(int id)
        {
            return await _context.ReportingDecisions
                .Include(rd => rd.Report)
                .Include(rd => rd.Admin)
                .FirstOrDefaultAsync(rd => rd.Id == id);
        }
    }
}
