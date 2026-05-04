using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITripRepository
    {
        Task AddAsync(Trip trip);
        Task UpdateAsync(Trip trip);
        Task DeleteAsync(int id);
        Task<List<Trip>> GetAllAsync();
        Task<Trip> GetByIdAsync(int id);
    }
}
