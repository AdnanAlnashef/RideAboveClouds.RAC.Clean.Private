using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.TrackDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITrackService
    {
        Task<int> AddTrackAsync(TrackDto track);
        Task UpdateTrackAsync(UpdateTrackDto track);
        Task DeleteTrackAsync(int trackId);
        Task<List<TrackDto>> GetllTracksAsync();
        Task<TrackDto> GetTrackByIdAsync(int trackId);
    }
}
