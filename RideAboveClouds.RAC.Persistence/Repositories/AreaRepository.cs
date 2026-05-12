using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class AreaRepository : GenericRepository<Area>, IAreaRepository
    {
        public AreaRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {

        }

        public async Task<List<Area>> GetAllAreasWithGovernorateDto()
        {
            var areas = await _context.Areas.Include(x => x.Governorate).ToListAsync();

            return areas;
        }

        public async Task<Area> GetAreaWithGovernorateDto(int id)
        {
            var area = await _context.Areas.Include(x => x.Governorate).FirstOrDefaultAsync(x => x.Id == id);

            return area;
        }
    }
}
