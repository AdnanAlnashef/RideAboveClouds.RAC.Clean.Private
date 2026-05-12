using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TrackRepository : GenericRepository<Track>, ITrackRepository
    {
        public TrackRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {

        }

        public async Task<List<Track>> GetAllTracksWithAreasAsync()
        {
            var tracks = await _context.Tracks.Include(x => x.StartingPoint).Include(x => x.EndingPoint).ToListAsync();
            return tracks;
        }

        public async Task<Track> GetTrackByIdWithAreaAsync(int id)
        {
            var track = await _context.Tracks.Include(x => x.StartingPoint).Include(x => x.EndingPoint).FirstOrDefaultAsync
                (x => x.Id == id);

            return track;
        }
    }
}
