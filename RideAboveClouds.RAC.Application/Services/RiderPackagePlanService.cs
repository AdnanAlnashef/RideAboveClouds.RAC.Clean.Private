using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.RiderPackagePlanValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class RiderPackagePlanService : IRiderPackagePlanService
    {
        private readonly IRiderPackagePlanRepository _riderPackagePlanRepository;
        private readonly IMapper _mapper;

        public RiderPackagePlanService(IRiderPackagePlanRepository riderPackagePlanRepository, IMapper mapper)
        {
            _mapper = mapper;
            _riderPackagePlanRepository = riderPackagePlanRepository;
        }

        public async Task<int> AddRiderPackagePlanAsync(CreateRiderPackagePlanDto riderPackagePlan)
        {
            var riderPackagePlanDtoValidator = new CreateRiderPackagePlanDtoValidator(_riderPackagePlanRepository);
            var validationResult = await riderPackagePlanDtoValidator.ValidateAsync(riderPackagePlan);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var plan = _mapper.Map<RiderPackagePlan>(riderPackagePlan);
            plan.ConfirmationCode = Guid.NewGuid();

            int id = await _riderPackagePlanRepository.CreateAsync(plan);

            return id;
        }

        public async Task ChangeIsActiveRiderPackagePlanAsync(int planId, bool isActive)
        {
            var plan = await _riderPackagePlanRepository.GetByIdAsync(planId);
            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            plan.IsActive = isActive;
            await _riderPackagePlanRepository.UpdateAsync(plan);
        }

        public async Task DeleteRiderPackagePlanAsync(int planId)
        {
            var plan = await _riderPackagePlanRepository.GetByIdAsync(planId);

            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            await _riderPackagePlanRepository.DeleteAsync(plan);
        }

        public async Task<List<RiderPackagePlanDto>> GetAllActiveRiderPackagePlansAsync()
        {
            var plans = await _riderPackagePlanRepository.GetAllActiveRiderPackagePlansAsync();

            var plansDto = _mapper.Map<List<RiderPackagePlanDto>>(plans);

            return plansDto;
        }

        public async Task<List<RiderPackagePlanDto>> GetAllRiderPackagePlansAsync()
        {
            var plans = await _riderPackagePlanRepository.GetAllAsync();

            var plansDto = _mapper.Map<List<RiderPackagePlanDto>>(plans);

            return plansDto;
        }

        public async Task<RiderPackagePlanDto> GetRiderPackgePlanByIdAsync(int planId)
        {
            var plan = await _riderPackagePlanRepository.GetByIdAsync(planId);

            if (plan is null)
                throw new NotFoundException("This plan not found.", planId);

            var planDto = _mapper.Map<RiderPackagePlanDto>(plan);

            return planDto;
        }

        public async Task UpdateRiderPackagePlanAsync(UpdateRiderPackagePlanDto updateRiderPackagePlan)
        {
            var plan = await _riderPackagePlanRepository.GetByIdAsync(updateRiderPackagePlan.Id);

            if (plan is null)
                throw new NotFoundException("This plan not found.", updateRiderPackagePlan.Id);

            var riderPackagePlanValidator = new UpdateRiderPackagePlanDtoValidator(_riderPackagePlanRepository);
            var validationResult = await riderPackagePlanValidator.ValidateAsync(updateRiderPackagePlan);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            _mapper.Map(updateRiderPackagePlan, plan);
            await _riderPackagePlanRepository.UpdateAsync(plan);
        }
    }
}
