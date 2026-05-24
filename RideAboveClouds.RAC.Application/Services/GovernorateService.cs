using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.GovernorateValidation;
using RideAboveClouds.RAC.Domain;


namespace RideAboveClouds.RAC.Application.Services
{
    public class GovernorateService : IGovernorateService
    {
        private readonly IGovernorateRepository _governorateRepository;
        private readonly IMapper _mapper;

        public GovernorateService(IGovernorateRepository governorateRepository, IMapper mapper)
        {
            _governorateRepository = governorateRepository;
            _mapper = mapper;
        }

        public async Task<int> AddGovernorateAsync(CreateGovernorateDto governorate)
        {
            var governorateValidator = new CreateGovernorateDtoValidator(_governorateRepository);
            var validationResult = await governorateValidator.ValidateAsync(governorate);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var gov = _mapper.Map<Governorate>(governorate);

            int id = await _governorateRepository.CreateAsync(gov);

            return id;
        }

        public async Task DeleteGovernorateAsync(int id)
        {
            var governorate = await _governorateRepository.GetByIdAsync(id);

            if (governorate is null)
                throw new NotFoundException("This governorate not found.", id);

            await _governorateRepository.DeleteAsync(governorate);
        }

        public async Task<List<GovernorateDto>> GetAllGovernoratesAsync()
        {
            var governorates = await _governorateRepository.GetAllAsync();

            var governoratesDto = _mapper.Map<List<GovernorateDto>>(governorates);

            return governoratesDto.ToList();
        }

        public async Task<GovernorateDto> GetGovernorateByIdAsync(int id)
        {
            var governorate = await _governorateRepository.GetByIdAsync(id);
            if (governorate is null)
                throw new NotFoundException("This governorate not found.", id);

            var governorateDto = _mapper.Map<GovernorateDto>(governorate);

            return governorateDto;
        }

        public async Task UpdateGovernorateAsync(GovernorateDto governorate)
        {
            var gov = await _governorateRepository.GetByIdAsync(governorate.Id);

            if (gov is null)
                throw new NotFoundException("This governorate not found.", governorate.Id);

            var governorateValidator = new UpdateGovernorateDtoValidator(_governorateRepository);

            var validationResult = await governorateValidator.ValidateAsync(governorate);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var governorateDomainModel = _mapper.Map<Governorate>(governorate);

            await _governorateRepository.UpdateAsync(governorateDomainModel);
        }
    }
}
