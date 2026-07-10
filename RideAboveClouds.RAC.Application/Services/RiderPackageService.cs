using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.RiderPackageValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class RiderPackageService : IRiderPackageService
    {
        private readonly IRiderPackageRepository _riderPackageRepository;
        private readonly IRiderPackagePlanRepository _riderPackagePlanRepository;
        private readonly IMapper _mapper;

        public RiderPackageService(IRiderPackageRepository riderPackageRepository, IMapper mapper
            ,IRiderPackagePlanRepository riderPackagePlanRepository)
        {
            _riderPackageRepository = riderPackageRepository;
            _riderPackagePlanRepository = riderPackagePlanRepository;
            _mapper = mapper;
        }

        public async Task<int> AddRiderPackageAsync(CreateRiderPackageDto riderPackageDto)
        {
            var packageValidator = new CreateRiderPackageDtoValidator(_riderPackageRepository);
            var validationResult = await packageValidator.ValidateAsync(riderPackageDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var plan = await _riderPackagePlanRepository.GetByIdAsync(riderPackageDto.RiderPackagePlanId);
            if (plan is null)
                throw new NotFoundException("This plan not found.", riderPackageDto.RiderPackagePlanId);

            var riderPackageDomain = _mapper.Map<RiderPackage>(riderPackageDto);

            riderPackageDomain.Status = false;
            riderPackageDomain.DurationInDays = plan.DurationInDays;
            riderPackageDomain.TripNumber = plan.TripNumber;
            riderPackageDomain.Price = plan.Price;

            int id = await _riderPackageRepository.CreateAsync(riderPackageDomain);

            return id;
        }

        public async Task DeleteRiderPackageAsync(int riderPackageId)
        {
            var package = await _riderPackageRepository.GetByIdAsync(riderPackageId);

            if (package is null)
                throw new NotFoundException("This Package not found.", riderPackageId);

            if (package.Status == true)
                throw new BadRequestException("You Can't Delete this package.");

            await _riderPackageRepository.DeleteAsync(package);
        }

        public async Task<List<RiderPackageDto>> GetAllRiderPackagesAsync()
        {
            var packs = await _riderPackageRepository.GetAllRiderPackagesWithDetailsAsync();

            var packsDto = _mapper.Map<List<RiderPackageDto>>(packs);

            return packsDto;
        }

        public async Task<List<RiderPackageDto>> GetAllActiveRiderPackagesAsync()
        {
            var packages = await _riderPackageRepository
                .GetAllActiveRiderPackagesWithDetailsAsync();

            return _mapper.Map<List<RiderPackageDto>>(packages);
        }

        public async Task<RiderPackageDto> GetRiderPackageByIdAsync(int riderPackageId)
        {
            var package = await _riderPackageRepository.GetRiderPackageWithDetailsByIdAsync(riderPackageId);

            if (package is null)
                throw new NotFoundException("This Package not found.", riderPackageId);

            var packDto = _mapper.Map<RiderPackageDto>(package);

            return packDto;
        }
    }
}
