using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ShopePackageValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ShopePackageService : IShopePackageService
    {
        private readonly IShopePackageRepository _shopePackageRepository;
        private readonly IShopeRepository _shopeRepository;
        private readonly IShopePackagePlanRepository _shopePackagePlanRepository;
        private readonly IMapper _mapper;

        public ShopePackageService(IShopePackageRepository shopePackageRepository, IShopeRepository shopeRepository,
            IMapper mapper, IShopePackagePlanRepository shopePackagePlanRepository)
        {
            _mapper = mapper;
            _shopePackageRepository = shopePackageRepository;
            _shopeRepository = shopeRepository;
            _shopePackagePlanRepository = shopePackagePlanRepository;
        }

        public async Task<int> AddShopePackageAsync(CreateShopePackageDto shopePackageDto)
        {
            var shopePackageValidator = new CreateShopePackageDtoValidator(_shopePackageRepository);
            var validationResult = await shopePackageValidator.ValidateAsync(shopePackageDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var plan = await _shopePackagePlanRepository.GetByIdAsync(shopePackageDto.ShopePachagePlanId);

            if (plan is null)
                throw new NotFoundException("This plan not found.", shopePackageDto.ShopePachagePlanId);

            var currentPackage = await _shopePackageRepository.GetShopePackageWithDetailsByIdAsync(shopePackageDto.ShopeId);
            if (currentPackage is not null)
                await _shopePackageRepository.DeleteAsync(currentPackage);

            var shopePackageDomain = _mapper.Map<ShopePackage>(shopePackageDto);

            shopePackageDomain.Status = false;
            shopePackageDomain.DurationInDays = plan.DurationInDays;
            shopePackageDomain.Price = plan.Price;

            int id = await _shopePackageRepository.CreateAsync(shopePackageDomain);

            return id;
        }

        public async Task DeleteShopePackageAsync(int shopePackageId)
        {
            var shopePackage = await _shopePackageRepository.GetByIdAsync(shopePackageId);

            if (shopePackage is null)
                throw new NotFoundException("This shope package not found.", shopePackageId);

            if (shopePackage.Status == true)
                throw new BadRequestException("This shope package is active. You can't delete it.");

            await _shopePackageRepository.DeleteAsync(shopePackage);
        }

        public async Task<List<ShopePackageDto>> GetAllShopePackagesAsync()
        {
            var packages = await _shopePackageRepository.GetAllShopePackagesWithDetailsAsync();

            var packagesDto = _mapper.Map<List<ShopePackageDto>>(packages);

            return packagesDto;
        }

        public async Task<List<ShopePackageDto>> GetAllActiveShopePackagesByGovernorateAsync(int governorateId)
        {
            var packages = await _shopePackageRepository
                .GetAllActiveShopePackagesByGovernorateAsync(governorateId);

            return _mapper.Map<List<ShopePackageDto>>(packages);
        }

        public async Task<ShopePackageDto> GetShopePackageByIdAsync(int shopePackageId)
        {
            var package = await _shopePackageRepository.GetShopePackageWithDetailsByIdAsync(shopePackageId);

            if (package is null)
                throw new NotFoundException("This shope package not found.", shopePackageId);

            var packageDto = _mapper.Map<ShopePackageDto>(package);

            return packageDto;
        }
    }
}
