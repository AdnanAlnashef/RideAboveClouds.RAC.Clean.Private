using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.PenaltyValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class PenaltyService : IPenaltyService
    {
        private readonly IPenaltyRepository _penaltyRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IUserRepository _userRepository;

        public PenaltyService(IPenaltyRepository penaltyRepository, IMapper mapper, 
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository)
        {
            _penaltyRepository = penaltyRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
            _userRepository = userRepository;
        }

        public async Task<int> AddPenaltyAsync(CreatePenaltyDto createPenaltyDto)
        {
            var penaltyValidator = new CreatePenaltyDtoValidator();
            var validationResult = await penaltyValidator.ValidateAsync(createPenaltyDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var penaltyDomain = _mapper.Map<Penalty>(createPenaltyDto);

            int id = await _penaltyRepository.CreateAsync(penaltyDomain);

            return id;
        }

        public async Task DeletePenaltyAsync(int penaltyId)
        {
            var penalty = await _penaltyRepository.GetByIdAsync(penaltyId);

            if (penalty is null)
                throw new NotFoundException("This penalty was not found.", penaltyId);

            await _penaltyRepository.DeleteAsync(penalty);
        }

        public async Task<List<PenaltyDto>> GetAllPenaltiesAsync()
        {
            return _mapper.Map<List<PenaltyDto>>(await _penaltyRepository.GetAllPenaltiesWithDetailsAsync());
        }

        public async Task<PenaltyDto> GetPenaltyByIdAsync(int penaltyId)
        {
            var penalty = await _penaltyRepository.GetPenaltyWithDetailsByIdAsync(penaltyId);

            if (penalty is null)
                throw new NotFoundException("This penalty was not found.", penaltyId);

            var penaltyDto = _mapper.Map<PenaltyDto>(penalty);

            return penaltyDto;
        }

        public async Task UpdatePenaltyAsync(UpdatePenaltyDto updatePenaltyDto)
        {
            var penalty = await _penaltyRepository.GetPenaltyWithDetailsByIdAsync(updatePenaltyDto.Id);

            if (penalty is null)
                throw new NotFoundException("This penalty was not found.", updatePenaltyDto.Id);

            var updatePenaltyValidator = new UpdatePenaltyDtoValidator();
            var validationResult = await updatePenaltyValidator.ValidateAsync(updatePenaltyDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var penaltyDomain = _mapper.Map<Penalty>(updatePenaltyDto);

            await _penaltyRepository.UpdateAsync(penaltyDomain);
        }
    }
}
