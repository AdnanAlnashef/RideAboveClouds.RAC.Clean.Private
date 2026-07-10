using AutoMapper;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Validations.PaymentPointValidation;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Services
{
    public class PaymentPointService : IPaymentPointService
    {
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IMapper _mapper;
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly IAuthServiceIdentity _authServiceIdentity;
        private readonly IUserRepository _userRepository;
        private readonly IGovernorateRepository _governorateRepository;

        public PaymentPointService(IPaymentPointRepository paymentPointRepository, IMapper mapper, 
            IUserServiceIdentity userServiceIdentity, IAuthServiceIdentity authServiceIdentity, IUserRepository userRepository
            , IGovernorateRepository governorateRepository)
        {
            _paymentPointRepository = paymentPointRepository;
            _mapper = mapper;
            _userServiceIdentity = userServiceIdentity;
            _authServiceIdentity = authServiceIdentity;
            _userRepository = userRepository;
            _governorateRepository = governorateRepository;
        }

        public async Task ChangeIsActivePointAsync(int pointId, bool isActive)
        {
            var point = await _paymentPointRepository.GetPaymentPointWithDetailsByIdAsync(pointId);

            if (point is null)
                throw new NotFoundException("This payment point not found.", pointId);

            point.IsActivePoint = isActive;
            await _paymentPointRepository.UpdateAsync(point);
        }

        public async Task<int> CreatePaymentPointAsync(CreatePaymentPointDto paymentPoint)
        {
            var pointValidator = new CreatePaymentPointValidator(_paymentPointRepository, _userServiceIdentity);
            var validationResult = await pointValidator.ValidateAsync(paymentPoint);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var applicationUser = _mapper.Map<PaymentPointRegistrationRequest>(paymentPoint);
            var response = await _authServiceIdentity.Register(applicationUser);

            var user = new User
            {
                ApplicationUserId = response.UserId,
                ExperianceYears = paymentPoint.ExperianceYears
            };

            var id = await _userRepository.CreateAsync(user);

            var point = _mapper.Map<PaymentPoint>(paymentPoint);
            point.IsActivePoint = false;
            point.WalletBalance = 0;
            point.TotalCommissionEarned = 0;
            point.UserId = id;

            var pointId = await _paymentPointRepository.CreateAsync(point);

            return pointId;
        }

        public async Task DeletePaymentPointAsync(int pointId)
        {
            var point = await _paymentPointRepository.GetByIdAsync(pointId);

            if (point is null)
                throw new NotFoundException("This paymnet point not found.", pointId);

            var user = await _userRepository.GetByIdAsync(point.UserId);

            var applicationUser = await _userServiceIdentity.GetUserByIdAsync(user.ApplicationUserId);

            await _paymentPointRepository.DeleteAsync(point);
            await _userRepository.DeleteAsync(user);
            await _userServiceIdentity.DeleteUserAsync(applicationUser.ApplicationUserId);
        }

        public async Task<List<PaymentPointDto>> GetAllPaymentPointsAsync()
        {
            var points = await _paymentPointRepository.GetAllPaymentPointsWithDetailsAsync();
            var users = await _userRepository.GetAllAsync();
            var usersIdentity = await _userServiceIdentity.GetUsersAsync();

            var pointsDto = _mapper.Map<List<PaymentPointDto>>(points);

            for(int i = 0; i < pointsDto.Count(); i++)
            {
                var user = users.FirstOrDefault(x => x.Id == points[i].UserId);
                var applicationUser = usersIdentity.FirstOrDefault(x => x.ApplicationUserId == user.ApplicationUserId);
                pointsDto[i].User.ApplicationUserId = user.ApplicationUserId;
                pointsDto[i].User.FirstName = applicationUser.FirstName;
                pointsDto[i].User.LastName = applicationUser.LastName;
                pointsDto[i].User.DisplayName = applicationUser.DisplayName;
                pointsDto[i].User.UserName = applicationUser.UserName;
                pointsDto[i].User.NationalId = applicationUser.NationalId;
                pointsDto[i].User.GovernorateId = applicationUser.GovernorateId;
                pointsDto[i].User.PhotoUrl = applicationUser.PhotoUrl;
                pointsDto[i].User.IsActive = applicationUser.IsActive;
                pointsDto[i].User.Banned = applicationUser.Banned;
                pointsDto[i].User.ExperianceYears = user.ExperianceYears;
                pointsDto[i].User.Email = applicationUser.Email;
                pointsDto[i].User.Password = applicationUser.Password;
            }

            return pointsDto;
        }

        public async Task<List<PaymentPointDto>> GetAllPaymentPointsByGovernorateAsync(int governorateId)
        {
            var paymentPoints = await _paymentPointRepository.GetAllPaymentPointsWithDetailsAsync();

            var paymentPointsDto = _mapper.Map<List<PaymentPointDto>>(paymentPoints);

            foreach (var point in paymentPointsDto)
                point.User = await _userServiceIdentity.GetUserByIdAsync(point.User.ApplicationUserId);

            return paymentPointsDto.Where(x => x.User.GovernorateId == governorateId).ToList();
        }

        public async Task<List<PaymentPointDto>> GetAllActivePaymentPointsByGovernorateAsync(int governorateId)
        {
            var paymentPoints = await _paymentPointRepository.GetAllPaymentPointsWithDetailsAsync();
            var activePaymentPoints = paymentPoints.Where(point => point.IsActivePoint).ToList();
            var paymentPointsDto = _mapper.Map<List<PaymentPointDto>>(activePaymentPoints);

            foreach (var point in paymentPointsDto)
                point.User = await _userServiceIdentity.GetUserByIdAsync(point.User.ApplicationUserId);

            return paymentPointsDto
                .Where(point => point.User.GovernorateId == governorateId)
                .ToList();
        }

        public async Task<PaymentPointDto> GetPaymentPointByIdAsync(int pointId)
        {
            var point = await _paymentPointRepository.GetPaymentPointWithDetailsByIdAsync(pointId);

            if (point is null)
                throw new NotFoundException("This payment point not found.", pointId);

            var user = await _userRepository.GetByIdAsync(point.UserId);
            var applicationUser = await _userServiceIdentity.GetUserByIdAsync(user.ApplicationUserId);

            var pointDto = _mapper.Map<PaymentPointDto>(point);

            pointDto.User.ApplicationUserId = user.ApplicationUserId;
            pointDto.User.FirstName = applicationUser.FirstName;
            pointDto.User.LastName = applicationUser.LastName;
            pointDto.User.DisplayName = applicationUser.DisplayName;
            pointDto.User.UserName = applicationUser.UserName;
            pointDto.User.NationalId = applicationUser.NationalId;
            pointDto.User.GovernorateId = applicationUser.GovernorateId;
            pointDto.User.PhotoUrl = applicationUser.PhotoUrl;
            pointDto.User.IsActive = applicationUser.IsActive;
            pointDto.User.Banned = applicationUser.Banned;
            pointDto.User.ExperianceYears = user.ExperianceYears;
            pointDto.User.Email = applicationUser.Email;
            pointDto.User.Password = applicationUser.Password;
            pointDto.User.Governorate = _mapper.Map<GovernorateDto>(await _governorateRepository.GetByIdAsync(applicationUser.GovernorateId));

            return pointDto;
        }

        public async Task<PaymentPointDto> GetPaymentPointByUserIdAsync(int userId)
        {
            var point = await _paymentPointRepository.GetPaymentPointWithDetailsByUserIdAsync(userId);

            if (point is null)
                throw new NotFoundException("Payment point was not found.", userId);

            var pointDto = _mapper.Map<PaymentPointDto>(point);

            pointDto.User = await _userServiceIdentity.GetUserByIdAsync(point.User.ApplicationUserId);
            pointDto.User.Id = point.User.Id;
            pointDto.User.ExperianceYears = point.User.ExperianceYears;
            pointDto.User.ApplicationUserId = point.User.ApplicationUserId;

            return pointDto;
        }

        public async Task UdpdatePaymentPointAsync(UpdatePaymentPointDto paymentPoint)
        {
            var point = await _paymentPointRepository.GetByIdAsync(paymentPoint.Id);

            if (point is null)
                throw new NotFoundException("This point not found.", paymentPoint.Id);

            var pointValidator = new UpdatePaymentPointValidator(_paymentPointRepository, _userServiceIdentity);
            var validationResult = await pointValidator.ValidateAsync(paymentPoint);

            if (validationResult.Errors.Any())
                throw new BadRequestException("Validation failed.", validationResult);

            var user = await _userRepository.GetByIdAsync(point.UserId);

            var applicationUser = await _userServiceIdentity.GetUserByIdAsync(user.ApplicationUserId);

            _mapper.Map(paymentPoint, point);
            _mapper.Map(paymentPoint, user);

            var updApplicationUser = new UpdateUserDto();

            updApplicationUser.FirstName = paymentPoint.FirstName;
            updApplicationUser.LastName = paymentPoint.LastName;
            updApplicationUser.DisplayName = paymentPoint.DisplayName;
            updApplicationUser.UserName = paymentPoint.UserName;
            updApplicationUser.NationalId = paymentPoint.NationalId;
            updApplicationUser.GovernorateId = paymentPoint.GovernorateId;
            updApplicationUser.PhotoUrl = paymentPoint.PhotoUrl;
            updApplicationUser.ExperianceYears = paymentPoint.ExperianceYears;
            updApplicationUser.Email = paymentPoint.Email;

            if (paymentPoint.Password is not null)
                updApplicationUser.Password = paymentPoint.Password;

            await _paymentPointRepository.UpdateAsync(point);
            await _userRepository.UpdateAsync(user);
            await _userServiceIdentity.UpdateUserAsync(updApplicationUser, applicationUser.ApplicationUserId);
        }
    }
}
