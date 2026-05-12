using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITrackRepository : IGenericRepository<Track>
    {
        Task<List<Track>> GetAllTracksWithAreasAsync();
        Task<Track> GetTrackByIdWithAreaAsync(int id);
    }
}
