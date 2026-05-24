using AutoMapper;
using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.AreaValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class AreaService : IAreaService
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IMapper _mapper;

        public AreaService(IAreaRepository areaRepository, IMapper mapper)
        {
            _areaRepository = areaRepository;
            _mapper = mapper;
        }

        public async Task<int> AddAreaAsync(CreateAreaDto area)
        {
            var areaValidator = new CreateAreaDtoValidator(_areaRepository);
            var validationResult = await areaValidator.ValidateAsync(area);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var areaDomainModel = _mapper.Map<Area>(area);

            return await _areaRepository.CreateAsync(areaDomainModel);
        }

        public async Task DeleteAreaAsync(int id)
        {
            var area = await _areaRepository.GetByIdAsync(id);

            if (area is null)
                throw new NotFoundException("This area not found.", id);

            await _areaRepository.DeleteAsync(area);
        }

        public async Task<List<AreaDto>> GetAllAreasAsync()
        {
            var areas = await _areaRepository.GetAllAreasWithGovernorateDto();

            var areasDto = _mapper.Map<List<AreaDto>>(areas);

            return areasDto;
        }

        public async Task<AreaDto> GetAreaByIdAsync(int id)
        {
            var area = await _areaRepository.GetAreaWithGovernorateDto(id);

            if (area is null)
                throw new NotFoundException("This area not found.", id);

            var areaDto = _mapper.Map<AreaDto>(area);

            return areaDto;
        }

        public async Task UpdateAreaAsync(AreaDto area)
        {
            var areaDomainModel = await _areaRepository.GetByIdAsync(area.Id);

            if (areaDomainModel is null)
                throw new NotFoundException("This area not found.", area.Id);

            var areaValidator = new UpdateAreaValidator(_areaRepository);
            var validationResult = await areaValidator.ValidateAsync(area);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            areaDomainModel.Name = area.Name;
            areaDomainModel.GovernorateId = area.GovernorateId;

            await _areaRepository.UpdateAsync(areaDomainModel);
        }
    }
}
