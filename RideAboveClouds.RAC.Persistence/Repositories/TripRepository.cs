using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TripRepository : ITripRepository
    {
        public async Task AddAsync(Trip trip)
        {
        }

        public async Task UpdateAsync(Trip trip)
        {
        }

        public async Task DeleteAsync(int id)
        {
        }

        public async Task<List<Trip>> GetAllAsync()
        {
            return new List<Trip>();
        }

        public async Task<Trip> GetByIdAsync(int id)
        {
            return null;
        }
    }
}
