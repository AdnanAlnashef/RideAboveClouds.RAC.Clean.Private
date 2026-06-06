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

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            var userDomain = await _userRepository.GetByIdAsync(userId);

            if (userDomain is null)
                throw new NotFoundException("The User : ", userId);

            var user = await _userServiceIdentity.GetUserByIdAsync(userDomain.ApplicationUserId);
            user.ExperianceYears = userDomain.ExperianceYears;
            user.Id = userId;

            return user;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var usersDomain = await _userRepository.GetAllAsync();

            var users = await _userServiceIdentity.GetUsersAsync();

            for (int i = 0; i < usersDomain.Count(); i++)
            {
                for (int j = 0; j < users.Count(); j++)
                    if (usersDomain[i].ApplicationUserId == users[j].ApplicationUserId)
                    {
                        users[j].ExperianceYears = usersDomain[i].ExperianceYears;
                        users[j].Id = usersDomain[i].Id;
                        break;
                    }
            }

            return users;
        }

        public async Task ChangeBannedForUserAsync(int userId, bool isBanned)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("The User : ", userId);

            await _identityServiceIdentity.ChangeBannedForUser(user.ApplicationUserId, isBanned);
        }

        public async Task ChangeIsActiveForUserAsync(int userId, bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("The User : ", userId);

            await _identityServiceIdentity.ChangeIsActiveForUser(user.ApplicationUserId, isActive);
        }

        public async Task<string> CreateUserBySuperAdminAsync(CreateUserBySuperAdminRequest request)
        {
            var createUserValidator = new BaseRegistrationRequestValidator(_userServiceIdentity);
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
            var userValidator = new UpdateUserDtoValidator(_userServiceIdentity);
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

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("This User not found.", userId);

            await _userServiceIdentity.DeleteUserAsync(user.ApplicationUserId);
            await _userRepository.DeleteAsync(user);
        }

        public async Task<UserDto> GetUserByApplicationUserAsync(string applicationUserId)
        {
            var userDomain = await _userRepository.GetUserByApplicationUserIdAsync(applicationUserId);

            var userDto = _mapper.Map<UserDto>(userDomain);

            return userDto;
        }
    }
}
