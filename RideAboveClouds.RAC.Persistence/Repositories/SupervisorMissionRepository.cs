using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class SupervisorMissionRepository : GenericRepository<SupervisorMission>, ISupervisorMissionRepository
    {
        public SupervisorMissionRepository(RACDatabaseContext context) : base(context)
        {
        }

        public async Task<List<SupervisorMission>> GetAllSupervisorMissionsWithDetailsAsync()
        {
            var supers = await _context.SupervisorMissions.Include(x => x.Supervisor)
                .Include(x => x.Trip).Include(x => x.Admin).ToListAsync();

            return supers;
        }

        public async Task<SupervisorMission> GetSupervisorMissionByIdWithDetailsAsync(int supervisorMissionId)
        {
            var super = await _context.SupervisorMissions.Include(x => x.Supervisor)
                .Include(x => x.Trip).Include(x => x.Admin).FirstOrDefaultAsync(x => x.Id == supervisorMissionId);

            return super;
        }
    }
}
