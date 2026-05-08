using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Validations.RegistrationValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IIdentityServiceIdentity _identityServiceIdentity;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserServiceIdentity userServiceIdentity, IIdentityServiceIdentity identityServiceIdentity, 
            IUserRepository userRepository, IMapper mapper)
        {
            _userServiceIdentity = userServiceIdentity;
            _identityServiceIdentity = identityServiceIdentity;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public string UserId { get; }

        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userServiceIdentity.GetUserByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("The User : ", userId);

            return user;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var users = await _userServiceIdentity.GetUsersAsync();

            return users;
        }

        public async Task ChangeBannedForUserAsync(string userId, bool isBanned)
        {
            //var user = await _userRepository.GetByIdAsync(userId);

            //if (user is null)
            //    throw new NotFoundException("The User : ", userId);

            await _identityServiceIdentity.ChangeBannedForUser(userId, isBanned);
        }

        public async Task ChangeIsActiveForUserAsync(string userId, bool isActive)
        {
            //var user = await _userRepository.GetByIdAsync(userId);

            //if (user is null)
            //    throw new NotFoundException("The User : ", userId);

            await _identityServiceIdentity.ChangeIsActiveForUser(userId, isActive);
        }

        public async Task<string> CreateUserBySuperAdminAsync(CreateUserBySuperAdminRequest request)
        {
            var createUserValidator = new BaseRegistrationRequestValidator();
            var validatorResult = await createUserValidator.ValidateAsync(request);

            if (validatorResult.Errors.Any())
                throw new BadRequestException("Invalid User Data", validatorResult);

            var userId = await _identityServiceIdentity.CreateUserAsync(request);

            var user = new User
            {
                ApplicationUserId = userId,
                ExperianceYears = request.ExperianceYears
            };

            await _userRepository.CreateAsync(user);

            return userId;
        }

        public async Task UpdateUserAsync(UpdateUserDto user)
        {
            var userValidator = new UpdateUserDtoValidator();
            var validationResult = await userValidator.ValidateAsync(user);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var usr = await _userRepository.GetByIdAsync(user.Id);
            if (usr is null)
                throw new NotFoundException("This user not exists.", user.Id);

            await _userServiceIdentity.UpdateUserAsync(user, usr.ApplicationUserId);

            var entityUser = _mapper.Map<User>(user);

            await _userRepository.UpdateAsync(entityUser);
        }

        public async Task DeleteUserAsync(string userId)
        {
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(x => x.ApplicationUserId == userId);

            await _userServiceIdentity.DeleteUserAsync(userId);
            await _userRepository.DeleteAsync(user);
        }
    }
}
