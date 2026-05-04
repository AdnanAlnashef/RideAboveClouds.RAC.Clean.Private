using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Models.TripDtos;
using RideAboveClouds.RAC.Domain;
using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class TripService : ITripService
    {
        private readonly ITripRepository _tripRepository;
        private readonly IMapper _mapper;

        public TripService(ITripRepository tripRepository, IMapper mapper)
        {
            _tripRepository = tripRepository;
            _mapper = mapper;
        }

        public async Task AddTripAsync(CreateTripDto dto)
        {
            var trip = _mapper.Map<Trip>(dto);
            await _tripRepository.AddAsync(trip);
        }

        public async Task UpdateTripAsync(UpdateTripDto dto)
        {
            var trip = await _tripRepository.GetByIdAsync(dto.Id);

            if (trip == null)
                return;

            _mapper.Map(dto, trip);

            await _tripRepository.UpdateAsync(trip);
        }

        public async Task DeleteTripAsync(int id)
        {
            await _tripRepository.DeleteAsync(id);
        }

        public async Task<List<TripDto>> GetAllTripsAsync()
        {
            var trips = await _tripRepository.GetAllAsync();

            return _mapper.Map<List<TripDto>>(trips);
        }

        public async Task<TripDto> GetTripByIdAsync(int id)
        {
            var trip = await _tripRepository.GetByIdAsync(id);

            if (trip == null)
                return null;

            return _mapper.Map<TripDto>(trip);
        }
    }
}
