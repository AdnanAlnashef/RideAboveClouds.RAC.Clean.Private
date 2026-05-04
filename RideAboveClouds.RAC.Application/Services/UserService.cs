using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Validations;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IIdentityServiceIdentity _identityServiceIdentity;
        private readonly IUserRepository _userRepository;

        public UserService(IUserServiceIdentity userServiceIdentity, IIdentityServiceIdentity identityServiceIdentity, 
            IUserRepository userRepository)
        {
            _userServiceIdentity = userServiceIdentity;
            _identityServiceIdentity = identityServiceIdentity;
            _userRepository = userRepository;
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
    }
}
