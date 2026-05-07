using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;


namespace RideAboveClouds.RAC.Application.Services
{
    public class GovernorateService : IGovernorateService
    {
        private readonly IGovernorateRepositorry _governorateRepository;
        private readonly IMapper _mapper;

        public GovernorateService(IGovernorateRepositorry governorateRepository, IMapper mapper)
        {
            _governorateRepository = governorateRepository;
            _mapper = mapper;
        }

        public async Task<List<GovernorateDto>> GetAllGovernoratesAsync()
        {
            var governorates = await _governorateRepository.GetAllAsync();

            var governoratesDto = _mapper.Map<List<GovernorateDto>>(governorates);

            return governoratesDto.ToList();
        }
    }
}
