using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Validations.SupervisorMissionValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class SupervisorMissionService : ISupervisorMissionService
    {
        private readonly ISupervisorMissionRepository _supervisorMissionRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public SupervisorMissionService(ISupervisorMissionRepository supervisorMissionRepository,
            IUserServiceIdentity userServiceIdentity, IUserRepository userRepository, IMapper mapper)
        {
            _supervisorMissionRepository = supervisorMissionRepository;
            _userServiceIdentity = userServiceIdentity;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<int> AddSupervisorMissionAsync(CreateSupervisorMissionDto supervisorMissionDto)
        {
            var supervisorMissionValidator = new CreateSupervisorMissionValidator();
            var validationResult = await supervisorMissionValidator.ValidateAsync(supervisorMissionDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var supervisorMissionDomain = _mapper.Map<SupervisorMission>(supervisorMissionDto);

            int id = await _supervisorMissionRepository.CreateAsync(supervisorMissionDomain);

            return id;
        }

        public async Task ChangeStatusForSupervisorMissionAsync(int missionId, bool status)
        {
            var mission = await _supervisorMissionRepository.GetByIdAsync(missionId);

            if (mission is null)
                throw new NotFoundException("This mission not found.", missionId);

            mission.Status = status;

            await _supervisorMissionRepository.UpdateAsync(mission);
        }

        public async Task DeleteSupervisorMissionAsync(int supervisorMissionId)
        {
            var super = await _supervisorMissionRepository.GetByIdAsync(supervisorMissionId);

            if (super is null)
                throw new NotFoundException("This supervisorMission was not found.", supervisorMissionId);

            await _supervisorMissionRepository.DeleteAsync(super);
        }

        public async Task<List<SupervisorMissionDto>> GetAllSupervisorMissionsAsync()
        {
            var supers = await _supervisorMissionRepository.GetAllSupervisorMissionsWithDetailsAsync();

            var supersDto = _mapper.Map<List<SupervisorMissionDto>>(supers);

            foreach(var sup in supersDto)
            {
                string x = sup.Supervisor.ApplicationUserId;
                string y = sup.Admin.ApplicationUserId;
                sup.Admin = await _userServiceIdentity.GetUserByIdAsync(y);
                sup.Supervisor = await _userServiceIdentity.GetUserByIdAsync(x);
                sup.Admin.ApplicationUserId = y;
                sup.Supervisor.ApplicationUserId = x;
            }

            return supersDto;
        }

        public async Task<SupervisorMissionDto> GetSupervisorMissionByIdAsync(int supervisorMissionId)
        {
            var super = await _supervisorMissionRepository.GetSupervisorMissionByIdWithDetailsAsync(supervisorMissionId);

            if (super is null)
                throw new NotFoundException("This Supervisor Mission was not found.", supervisorMissionId);

            var superDto = _mapper.Map<SupervisorMissionDto>(super);

            string x = superDto.Admin.ApplicationUserId;
            string y = superDto.Supervisor.ApplicationUserId;
            superDto.Admin = await _userServiceIdentity.GetUserByIdAsync(x);
            superDto.Supervisor = await _userServiceIdentity.GetUserByIdAsync(y);
            superDto.Admin.ApplicationUserId = x;
            superDto.Supervisor.ApplicationUserId = y;

            return superDto;
        }

        public async Task UpdateSupervisorMissionAsync(UpdateSuperMissionDto superMissionDto)
        {
            var supervisorMissionValidator = new UpdateSupervisorMissionValidator();
            var validationResult = await supervisorMissionValidator.ValidateAsync(superMissionDto);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var superDomain = _mapper.Map<SupervisorMission>(superMissionDto);

            await _supervisorMissionRepository.UpdateAsync(superDomain);
        }
    }
}
