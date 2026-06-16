using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ShopeValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ShopeService : IShopeService
    {
        private readonly IShopeRepository _shopeRepository;
        private readonly IShopePackageRepository _shopePackageRepository;
        private readonly IMapper _mapper;

        public ShopeService(IShopeRepository shopeRepository, IMapper mapper,
            IShopePackageRepository shopePackageRepository)
        {
            _shopeRepository = shopeRepository;
            _mapper = mapper;
            _shopePackageRepository = shopePackageRepository;
        }

        public async Task<Guid> AddShopeAsync(CreateShopeDto shopeDto)
        {
            var shopeValidator = new CreateShopeDtoValidator(_shopeRepository);
            var validationResult = await shopeValidator.ValidateAsync(shopeDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed", validationResult);

            var shopeDomain = _mapper.Map<Shope>(shopeDto);

            shopeDomain.Code = Guid.NewGuid();

            int id = await _shopeRepository.CreateAsync(shopeDomain);

            return shopeDomain.Code;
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
            var shopes = await _shopeRepository.GetAllShopesWithDetailsAsync();

            var shopesDto = _mapper.Map<List<ShopeDto>>(shopes);

            return shopesDto;
        }

        public async Task<List<ShopeDto>> GetAllShopesByGovernorateAsync(int governorateId)
        {
            List<ShopeDto> ShopesDto = new List<ShopeDto>();

            var packages = await _shopePackageRepository.GetAllShopePackagesWithDetailsAsync();

            var packagesDto = _mapper.Map<List<ShopePackageDto>>(packages);

            foreach (var pack in packagesDto)
                if (pack.Status == true && pack.Shope.Area.GovernorateId == governorateId)
                    ShopesDto.Add(pack.Shope);

            return ShopesDto;
        }

        public async Task<ShopeDto> GetShopeByCodeAsync(Guid code)
        {
            var shope = await _shopeRepository.GetShopeWithDetailsByCodeAsync(code);

            if (shope is null)
                throw new NotFoundException("This shope not found.", code);

            var shopeDto = _mapper.Map<ShopeDto>(shope);

            return shopeDto;
        }

        public async Task<ShopeDto> GetShopeByIdAsync(int shopeId)
        {
            var shope = await _shopeRepository.GetShopeWithDetailsByIdAsync(shopeId);

            if (shope is null)
                throw new NotFoundException("This shope not found.", shopeId);

            var shopeDto = _mapper.Map<ShopeDto>(shope);

            return shopeDto;
        }

        public async Task<bool> ShopeIsExistsAsync(Guid code)
        {
            var shopes = await _shopeRepository.GetAllAsync();

            return shopes.Any(s => s.Code == code);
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

            if (shopeDto.ShopePhoto is null)
                shopeDto.ShopePhoto = shope.ShopePhoto;

            if (shopeDto.LogoUrl is null)
                shopeDto.LogoUrl = shope.LogoUrl;

            _mapper.Map(shopeDto, shope);

            await _shopeRepository.UpdateAsync(shope);
        }
    }
}
