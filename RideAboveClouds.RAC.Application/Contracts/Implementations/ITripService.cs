using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.TripDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ITripService
    {
        Task AddTripAsync(CreateTripDto dto);
        Task UpdateTripAsync(UpdateTripDto dto);
        Task DeleteTripAsync(int id);
        Task<List<TripDto>> GetAllTripsAsync();
        Task<TripDto> GetTripByIdAsync(int id);
    }
}
