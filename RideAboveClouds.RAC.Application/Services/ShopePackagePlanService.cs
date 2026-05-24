using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.ShopePackagePlanValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class ShopePackagePlanService : IShopePackagePlanService
    {
        private readonly IShopePackagePlanRepository _shopePackagePlanRepository;
        private readonly IMapper _mapper;

        public ShopePackagePlanService(IShopePackagePlanRepository shopePackagePlanRepository
            , IMapper mapper)
        {
            _shopePackagePlanRepository = shopePackagePlanRepository;
            _mapper = mapper;
        }

        public async Task<int> AddShopePackagePlanAsync(CreateShopePackagePlanDto shopePackagePlan)
        {
            var planValidator = new CreateShopePackagePlanDtoValidator(_shopePackagePlanRepository);
            var validationResult = await planValidator.ValidateAsync(shopePackagePlan);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var shopePackagePlanDomainModel = _mapper.Map<ShopePackagePlan>(shopePackagePlan);

            shopePackagePlanDomainModel.ConfirmationCode = Guid.NewGuid();

            await _shopePackagePlanRepository.CreateAsync(shopePackagePlanDomainModel);
            return shopePackagePlanDomainModel.Id;
        }

        public async Task ChangeIsActiveShopePackagePlanAsync(int planId, bool isActive)
        {
            var plan = await _shopePackagePlanRepository.GetByIdAsync(planId);
            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            plan.IsActive = isActive;
            await _shopePackagePlanRepository.UpdateAsync(plan);
        }

        public async Task DeleteShopePackagePlanAsync(int planId)
        {
            var plan = await _shopePackagePlanRepository.GetByIdAsync(planId);
            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            await _shopePackagePlanRepository.DeleteAsync(plan);
        }

        public async Task<List<ShopePackagePlanDto>> GetAllShopePackagePlansAsync()
        {
            var plans = await _shopePackagePlanRepository.GetAllAsync();
            var plansDomainModel = _mapper.Map<List<ShopePackagePlanDto>>(plans);

            return plansDomainModel.ToList();
        }

        public async Task<ShopePackagePlanDto> GetShopePackgePlanByIdAsync(int planId)
        {
            var plan = await _shopePackagePlanRepository.GetByIdAsync(planId);
            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            var planDomainModel = _mapper.Map<ShopePackagePlanDto>(plan);
            return planDomainModel;
        }

        public async Task UpdateShopePackagePlanAsync(UpdateShopePackagePlanDto updateShopePackagePlan)
        {
            var plan = await _shopePackagePlanRepository.GetByIdAsync(updateShopePackagePlan.Id);
            if (plan is null)
                throw new NotFoundException("This plan does not found.", updateShopePackagePlan.Id);

            var planValidator = new UpdateShopePackagePlanDtoValidator(_shopePackagePlanRepository);
            var validationResult = await planValidator.ValidateAsync(updateShopePackagePlan);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var planDomainModel = _mapper.Map<ShopePackagePlan>(updateShopePackagePlan);
            await _shopePackagePlanRepository.UpdateAsync(planDomainModel);
        }
    }
}
