using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITripRepository : IGenericRepository<Trip>
    {
        Task<List<Trip>> GetAllTripsWithDetailsAsync();
        Task<Trip> GetTripWithDetailsByIdAsync(int tripeId);
    }
}
