using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ShopeValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ShopeService : IShopeService
    {
        private readonly IShopeRepository _shopeRepository;
        private readonly IMapper _mapper;

        public ShopeService(IShopeRepository shopeRepository, IMapper mapper)
        {
            _shopeRepository = shopeRepository;
            _mapper = mapper;
        }

        public async Task<int> AddShopeAsync(CreateShopeDto shopeDto)
        {
            var shopeValidator = new CreateShopeDtoValidator(_shopeRepository);
            var validationResult = await shopeValidator.ValidateAsync(shopeDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var shopeDomain = _mapper.Map<Shope>(shopeDto);

            int id = await _shopeRepository.CreateAsync(shopeDomain);

            return id;
        }

        public async Task DeleteShopeAsync(int shopeId)
        {
            var shope = await _shopeRepository.GetByIdAsync(shopeId);

            if (shope is null)
                throw new NotFoundException("This Shope not found.", shopeId);

            await _shopeRepository.DeleteAsync(shope);
        }

        public async Task<List<ShopeDto>> GetAllShopesAsync()
        {
            var shopes = await _shopeRepository.GetAllAsync();

            var shopesDto = _mapper.Map<List<ShopeDto>>(shopes);

            return shopesDto;
        }

        public async Task<ShopeDto> GetShopeByIdAsync(int shopeId)
        {
            var shope = await _shopeRepository.GetByIdAsync(shopeId);

            if (shope is null)
                throw new NotFoundException("This shope not found.", shopeId);

            var shopeDto = _mapper.Map<ShopeDto>(shope);

            return shopeDto;
        }

        public async Task UpdateShopeAsync(UpdateShopeDto shopeDto)
        {
            var shope = await _shopeRepository.GetByIdAsync(shopeDto.Id);

            if (shope is null)
                throw new NotFoundException("This shope not found.", shopeDto.Id);

            var shopeValidator = new UpdateShopeDtoValidator(_shopeRepository);
            var validationResult = await shopeValidator.ValidateAsync(shopeDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            _mapper.Map(shopeDto, shope);

            await _shopeRepository.UpdateAsync(shope);
        }
    }
}
