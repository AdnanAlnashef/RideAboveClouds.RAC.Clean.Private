using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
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
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly IGovernorateRepository _governorateRepository;

        public UserService(IUserServiceIdentity userServiceIdentity, IIdentityServiceIdentity identityServiceIdentity, 
            IUserRepository userRepository, IMapper mapper, ISubscriptionTripRepository subscriptionTripRepository,
            IGovernorateRepository governorateRepository)
        {
            _userServiceIdentity = userServiceIdentity;
            _identityServiceIdentity = identityServiceIdentity;
            _userRepository = userRepository;
            _mapper = mapper;
            _subscriptionTripRepository = subscriptionTripRepository;
            _governorateRepository = governorateRepository;
        }

        public string UserId { get; }

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            var userDomain = await _userRepository.GetByIdAsync(userId);

            if (userDomain is null)
                throw new NotFoundException("The User : ", userId);

            var user = await _userServiceIdentity.GetUserByIdAsync(userDomain.ApplicationUserId);

            user.Governorate = _mapper.Map<GovernorateDto>(await _governorateRepository.GetByIdAsync(user.GovernorateId));

            user.ExperianceYears = userDomain.ExperianceYears;
            user.Id = userId;

            return user;
        }

        public async Task<List<UserDto>> GetUsersAsync(string? role)
        {
            var usersDomain = await _userRepository.GetAllAsync();

            var users = await _userServiceIdentity.GetUsersAsync(role);

            for (int i = 0; i < users.Count(); i++)
            {
                for (int j = 0; j < usersDomain.Count(); j++)
                    if (usersDomain[j].ApplicationUserId == users[i].ApplicationUserId)
                    {
                        users[i].ExperianceYears = usersDomain[j].ExperianceYears;
                        users[i].Id = usersDomain[j].Id;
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

            if (user.PhotoFile is not null)
            {
                using var ms = new MemoryStream();
                await user.PhotoFile.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                user.PhotoUrl = Convert.ToBase64String(imageBytes);
            }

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

            userDto = await _userServiceIdentity.GetUserByIdAsync(userDomain.ApplicationUserId);
            userDto.Id = userDomain.Id;
            userDto.ExperianceYears = userDomain.ExperianceYears;
            userDto.ApplicationUserId = userDomain.ApplicationUserId;

            return userDto;
        }

        public async Task<List<UserForMobileApplicationDto>> GetFirst100UsersSortDescAsync()
        {
            var users = await _userRepository.GetAllAsync();

            var applicationUsers = await _userServiceIdentity.GetUsersAsync("Rider");

            var subscriptionTrips =
                await _subscriptionTripRepository.GetAllSubscriptionTripsWithDetailesAsync();

            var identityDictionary = applicationUsers.ToDictionary(x => x.ApplicationUserId);

            var statistics = subscriptionTrips
                .Where(x => x.Status)
                .GroupBy(x => x.SubscriberId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        TripNumber = g.Count(),
                        TotalKM = g.Sum(x => x.Trip?.Track?.TotalDistance ?? 0)
                    });

            var result = users
                .Where(u => identityDictionary.ContainsKey(u.ApplicationUserId))
                .Select(u =>
                {
                    var identityUser = identityDictionary[u.ApplicationUserId];

                    statistics.TryGetValue(u.Id, out var stat);

                    return new UserForMobileApplicationDto
                    {
                        Id = u.Id,
                        ApplicationUserId = u.ApplicationUserId,
                        FirstName = identityUser.FirstName,
                        LastName = identityUser.LastName,
                        DisplayName = identityUser.DisplayName,
                        GovernorateId = identityUser.GovernorateId,
                        Governorate = identityUser.Governorate,
                        PhotoUrl = identityUser.PhotoUrl,
                        IsActive = identityUser.IsActive,
                        ExperianceYears = u.ExperianceYears,
                        PhoneNumber = identityUser.PhoneNumber,

                        TripNumber = stat?.TripNumber ?? 0,
                        TotalKM = stat?.TotalKM ?? 0
                    };
                })
                .OrderByDescending(x => x.TripNumber)
                .ThenByDescending(x => x.TotalKM)
                .Take(100)
                .ToList();

            return result;
        }

        public async Task<List<UserDto>> GetAllUsersByGovernorateAdminAsync(string adminId, string? role = null)
        {
            var admin = await _userServiceIdentity.GetUserByIdAsync(adminId);

            if (admin is null)
                throw new NotFoundException("This admin was not found.", adminId);

            var users = await _userRepository.GetAllAsync();

            List<UserDto> usersDto = new List<UserDto>();

            if (!string.IsNullOrEmpty(role))
                usersDto = await _userServiceIdentity.GetAllUsersByGovernorateWithRoleAsync(admin.GovernorateId, role);
            else
                usersDto = await _userServiceIdentity.GetAllUsersByGovernorateAsync(admin.GovernorateId);

            for (int i = 0; i < usersDto.Count; i++)
            {
                for (int j = 0; j < users.Count; j++)
                {
                    if (usersDto[i].ApplicationUserId == users[j].ApplicationUserId)
                    {
                        usersDto[i].Id = users[j].Id;
                        usersDto[i].ExperianceYears = users[j].ExperianceYears;
                        break;
                    }
                }
            }

            return usersDto;
        }

        public async Task<string> GetRoleForUserAsync(string userId)
        {
            var roles = await _userServiceIdentity.GetRolesForUserAsync(userId);

            if (roles is null)
                throw new NotFoundException("Some thing errors.", userId);

            return roles[0];
        }
    }
}
