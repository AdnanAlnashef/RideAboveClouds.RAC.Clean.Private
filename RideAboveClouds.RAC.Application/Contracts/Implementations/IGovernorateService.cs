using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IGovernorateService
    {
        Task<List<GovernorateDto>> GetAllGovernoratesAsync();
        Task<int> AddGovernorateAsync(CreateGovernorateDto governorate);
        Task UpdateGovernorateAsync(GovernorateDto governorate);
        Task DeleteGovernorateAsync(int id);
        Task<GovernorateDto> GetGovernorateByIdAsync(int id);
    }
}
